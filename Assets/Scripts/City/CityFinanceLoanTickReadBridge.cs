using System.Reflection;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Reads loan tick state from CityFinanceSystem without editing the frozen finance file.</summary>
    public static class CityFinanceLoanTickReadBridge
    {
        private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic;

        public static bool TryReadLastLoanInstallmentPaid(CityFinanceSystem finance, out bool paid)
        {
            paid = false;
            if (finance == null)
            {
                return false;
            }

            FieldInfo field = typeof(CityFinanceSystem).GetField("lastLoanInstallmentPaid", InstanceFlags);
            if (field == null)
            {
                return false;
            }

            object value = field.GetValue(finance);
            if (value is bool boolValue)
            {
                paid = boolValue;
                return true;
            }

            return false;
        }
    }
}
