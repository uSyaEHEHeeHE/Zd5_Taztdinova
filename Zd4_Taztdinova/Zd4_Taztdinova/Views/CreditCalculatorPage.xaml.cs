using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Zd4_Taztdinova.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CreditCalculatorPage :ContentPage
    {
        public CreditCalculatorPage()
        {
            InitializeComponent();

            // По умолчанию выбран аннуитетный платёж
            PaymentTypePicker.SelectedIndex = 0;

            AmountEntry.TextChanged += OnCalculate;
            TermEntry.TextChanged += OnCalculate;
            PaymentTypePicker.SelectedIndexChanged += OnCalculate;
            RateSlider.ValueChanged += (s, e) =>
            {
                RateLabel.Text = $"{e.NewValue:F0}%";
                OnCalculate(s, e);
            };
        }

        private void OnCalculate(object sender, EventArgs e)
        {
            // Проверка суммы
            if (string.IsNullOrWhiteSpace(AmountEntry.Text) ||
                !double.TryParse(AmountEntry.Text, out double amount) || amount <= 0)
            {
                MonthlyPaymentLabel.Text = "Ежемесячный платеж: ...";
                TotalPaymentLabel.Text = "Общая сумма: ...";
                OverpaymentLabel.Text = "Переплата: ...";
                return;
            }

            // Проверка срока
            if (string.IsNullOrWhiteSpace(TermEntry.Text) ||
                !int.TryParse(TermEntry.Text, out int months) || months <= 0)
            {
                MonthlyPaymentLabel.Text = "Ежемесячный платеж: ...";
                TotalPaymentLabel.Text = "Общая сумма: ...";
                OverpaymentLabel.Text = "Переплата: ....";
                return;
            }

            double yearlyRate = RateSlider.Value;
            double monthlyRate = yearlyRate / 100 / 12;

            int selectedType = PaymentTypePicker.SelectedIndex;

            double totalPayment;
            string monthlyText;

            // 0 - Аннуитетный, 1 - Дифференцированный, 2 - Фиксированный
            if (selectedType == 0) // АННУИТЕТНЫЙ
            {
                double monthlyPayment;
                if (monthlyRate > 0)
                {
                    double pow = Math.Pow(1 + monthlyRate, months);
                    monthlyPayment = amount * monthlyRate * pow / (pow - 1);
                }
                else
                {
                    monthlyPayment = amount / months;
                }
                totalPayment = monthlyPayment * months;
                monthlyText = $"Ежемесячный платеж: {monthlyPayment:F2} ₽";
            }
            else if (selectedType == 1) // ДИФФЕРЕНЦИРОВАННЫЙ
            {
                double principalPerMonth = amount / months;
                double firstPayment = principalPerMonth + (amount * monthlyRate);
                double lastPayment = principalPerMonth + (principalPerMonth * monthlyRate);
                totalPayment = amount * (1 + monthlyRate * (months + 1) / 2);
                monthlyText = $"Платёж: от {firstPayment:F2} до {lastPayment:F2} ₽";
            }
            else // ФИКСИРОВАННЫЙ
            {
                double fixedCommission = 500;

                // Сумма основного долга в месяц
                double principalPerMonth = amount / months;

                // Проценты за первый месяц
                double firstMonthInterest = amount * monthlyRate;

                // Ежемесячный платёж = долг + фикс.комиссия + проценты
                double monthlyPayment = principalPerMonth + fixedCommission + firstMonthInterest;

                // Общая сумма = платёж * количество месяцев
                totalPayment = monthlyPayment * months;

                monthlyText = $"Ежемесячный платеж (фикс.): {monthlyPayment:F2} ₽";
            }

            double overpayment = totalPayment - amount;

            MonthlyPaymentLabel.Text = monthlyText;
            TotalPaymentLabel.Text = $"Общая сумма: {totalPayment:F2} ₽";
            OverpaymentLabel.Text = $"Переплата: {overpayment:F2} ₽";
        }
    }
}