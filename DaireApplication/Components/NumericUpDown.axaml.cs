using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DaireApplication.Components
{
    public partial class NumericUpDown : UserControl
    {
        private CancellationTokenSource _cancellationTokenSource;
        private bool _isLongPress = false;

        // Styled properties
        public static readonly StyledProperty<float> ValueProperty =
            AvaloniaProperty.Register<NumericUpDown, float>(nameof(Value), 0f);

        public static readonly StyledProperty<string> UnitProperty =
            AvaloniaProperty.Register<NumericUpDown, string>(nameof(Unit), "");

        public static readonly StyledProperty<string> TagIdentifierProperty =
            AvaloniaProperty.Register<NumericUpDown, string>(nameof(TagIdentifier), "");

        public static readonly StyledProperty<IBrush> ValueForegroundProperty =
            AvaloniaProperty.Register<NumericUpDown, IBrush>(nameof(ValueForeground), Brushes.Red);

        public static readonly StyledProperty<bool> CanGoNegativeProperty =
            AvaloniaProperty.Register<NumericUpDown, bool>(nameof(CanGoNegative), false);

        // Properties
        public float Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public string Unit
        {
            get => GetValue(UnitProperty);
            set => SetValue(UnitProperty, value);
        }

        public string TagIdentifier
        {
            get => GetValue(TagIdentifierProperty);
            set => SetValue(TagIdentifierProperty, value);
        }

        public IBrush ValueForeground
        {
            get => GetValue(ValueForegroundProperty);
            set => SetValue(ValueForegroundProperty, value);
        }

        public bool CanGoNegative
        {
            get => GetValue(CanGoNegativeProperty);
            set => SetValue(CanGoNegativeProperty, value);
        }

        // Events
        public event EventHandler<ValueChangedEventArgs> ValueChanged;

        public NumericUpDown()
        {
            InitializeComponent();
            PropertyChanged += OnPropertyChanged;
            UpdateDisplay();
        }

        private void OnPropertyChanged(object sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == ValueProperty || e.Property == UnitProperty || e.Property == ValueForegroundProperty)
            {
                UpdateDisplay();
            }
        }

        private void UpdateDisplay()
        {
            if (ValueTextBlock != null)
            {
                ValueTextBlock.Text = $"{Value:F1}{Unit}";
                ValueTextBlock.Foreground = ValueForeground;
            }
        }

        private void OnPlusClick(object sender, RoutedEventArgs e)
        {
            if (!_isLongPress)
            {
                IncrementValue();
            }
        }

        private void OnMinusClick(object sender, RoutedEventArgs e)
        {
            if (!_isLongPress)
            {
                DecrementValue();
            }
        }

        private void IncrementValue()
        {
            if (CanGoNegative || Value >= 0)
            {
                Value += 1.0f;
                OnValueChanged();
            }
            else if (!CanGoNegative && Value < 0)
            {
                Value += 1.0f;
                OnValueChanged();
            }
        }

        private void DecrementValue()
        {
            if (CanGoNegative)
            {
                Value -= 1.0f;
                OnValueChanged();
            }
            else if (!CanGoNegative && Value > 0)
            {
                Value -= 1.0f;
                OnValueChanged();
            }
        }

        private void OnValueChanged()
        {
            ValueChanged?.Invoke(this, new ValueChangedEventArgs(TagIdentifier, Value));
        }

        private async void OnLongPress(object sender, HoldingRoutedEventArgs e)
        {
            if (e.HoldingState == HoldingState.Started)
            {
                _isLongPress = true;
                bool isIncrement = sender == PlusButton;
                await ChangeValueRapidly(isIncrement);
                e.Handled = true;
            }
            else if (e.HoldingState == HoldingState.Completed || e.HoldingState == HoldingState.Cancelled)
            {
                _isLongPress = false;
                _cancellationTokenSource?.Cancel();
            }
        }

        private async Task ChangeValueRapidly(bool isIncrement)
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource = new CancellationTokenSource();
            var token = _cancellationTokenSource.Token;

            while (!token.IsCancellationRequested)
            {
                if (isIncrement)
                {
                    IncrementValue();
                }
                else
                {
                    DecrementValue();
                }

                await Task.Delay(150, token);
            }
        }
    }

    public class ValueChangedEventArgs : EventArgs
    {
        public string TagIdentifier { get; }
        public float Value { get; }

        public ValueChangedEventArgs(string tagIdentifier, float value)
        {
            TagIdentifier = tagIdentifier;
            Value = value;
        }
    }
} 