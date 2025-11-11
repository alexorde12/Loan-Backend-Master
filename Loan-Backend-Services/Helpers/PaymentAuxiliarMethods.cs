using Loan_Backend_Models.Dtos.Transactions;

namespace Loan_Backend_Services.Helpers
{
    public static class PaymentAuxiliarMethods
    {
        public static PaymentTransactionResultDto RegisterPayment(PaymentTransactionDto paymentIfo)
        {
            // 1. Calcular la Tasa de Interés Mensual (i)
            decimal monthlyInterestRate = paymentIfo.Interest / 100m / 12m;

            // 2. Calcular los Intereses Devengados en este mes
            // Interés = Principal Pendiente * Tasa de Interés Mensual
            paymentIfo.InterestPaid = Math.Round(paymentIfo.PendingAmount * monthlyInterestRate, 2);

            // 3. Determinar la Amortización de Capital

            // Si el monto pagado es menor o igual al interés, to-do o la mayoría va a intereses.
            if (paymentIfo.AmountPaid <= paymentIfo.InterestPaid)
            {
                paymentIfo.AmortizedCapital = 0m;
                // Si no cubre ni el interés, el capital sigue igual y los intereses no pagados se acumulan
                // (esto es una simplificación; en la vida real, podría haber mora o refinanciación).
                // Para esta función, asumimos que si pagó algo, cubre *al menos* ese monto de interés.
                if (paymentIfo.AmountPaid < paymentIfo.InterestPaid)
                {
                    // Solo se registra el interés que se ha cubierto
                    paymentIfo.InterestPaid = paymentIfo.AmountPaid;
                }
            }
            else // Si el pago cubre los intereses y algo más
            {
                // El resto del pago se destina a reducir el principal (capital)
                paymentIfo.AmortizedCapital = paymentIfo.AmountPaid - paymentIfo.InterestPaid;

                // Asegurar que el capital amortizado no sea mayor que el principal pendiente
                if (paymentIfo.AmortizedCapital > paymentIfo.PendingAmount)
                {
                    paymentIfo.AmortizedCapital = paymentIfo.PendingAmount;
                    // Ajustar intereses pagados si el pago fue extraordinario y el préstamo termina
                    paymentIfo.InterestPaid = paymentIfo.AmountPaid - paymentIfo.AmortizedCapital;
                }
            }

            // 4. Calcular el Nuevo Principal Pendiente
            decimal newAmount = paymentIfo.PendingAmount - paymentIfo.AmortizedCapital;

            return new PaymentTransactionResultDto
            {
                NewPendingAmount = newAmount,
                InterestPaid = paymentIfo.InterestPaid,
                AmortizedCapital = paymentIfo.AmortizedCapital
            };
        }
    }
}
