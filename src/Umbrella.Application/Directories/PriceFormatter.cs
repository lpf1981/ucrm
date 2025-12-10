using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    [RemoteService(IsEnabled = false)]
    public class PriceFormatter : ApplicationService, IPriceFormatter
    {
        #region Fields

        private readonly IMeasureAppService _measureService;

        /// <summary>
        /// 税收类型
        /// </summary>
        public int TaxDisplayType { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// 价格格式化程序
        /// </summary>
        /// <param name="currencyService">货币程序</param>
        /// <param name="measureService">测量服务</param>
        /// <param name="productSettingService">设置</param>
        public PriceFormatter(
            IMeasureAppService measureService)
        {
            _measureService = measureService;
        }

        #endregion

        #region Methods

        #region 设置价格格式

        /// <summary>
        /// 设置价格格式
        /// </summary>
        /// <param name="price">价格</param>
        /// <returns>返回格式后价格.</returns>
        public async Task<string> FormatPriceAsync(decimal price)
        {
            return await FormatPriceAsync(price, true);
        }
        #endregion

        #region 设置价格格式

        /// <summary>
        /// 设置价格格式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <param name="targetCurrency">目标货币</param>
        /// <returns>返回格式后价格.</returns>
        public async Task<string> FormatPriceAsync(decimal price, bool showCurrency)
        {
            var priceIncludesTax = TaxDisplayType == 0;

            return await FormatPriceAsync(price, showCurrency, priceIncludesTax);
        }
        #endregion

        #region 设置价格格式

        /// <summary>
        /// 设置价格格式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <param name="currencyCode">货币代码</param>
        /// <param name="language">语言信息</param>
        /// <param name="priceIncludesTax">表示价格是否含税的值</param>
        /// <returns>返回格式后价格</returns>
        public async Task<string> FormatPriceAsync(decimal price, bool showCurrency, bool priceIncludesTax)
        {
            return await FormatPriceAsync(price, showCurrency, priceIncludesTax);
        }
        #endregion


        #region 设置价格格式

        /// <summary>
        /// 设置价格格式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值y</param>
        /// <param name="targetCurrency">目标货币</param>
        /// <param name="language">语言信息</param>
        /// <param name="priceIncludesTax">表示价格是否含税的值</param>
        /// <param name="showTax">指示是否显示税后缀的值</param>
        /// <returns>返回格式后价格</returns>
        public async Task<string> FormatPriceAsync(decimal price, bool showCurrency, bool priceIncludesTax, bool showTax)
        {
            var currencyString = GetCurrencyString(price, showCurrency);
            if (!showTax)
            {
                return currencyString;
            }

            // 显示税后缀
            string formatStr;
            if (priceIncludesTax)
            {
                formatStr = L["Products.InclTaxSuffix"];
                if (string.IsNullOrEmpty(formatStr))
                {
                    formatStr = "{0} incl tax";
                }
            }
            else
            {
                formatStr = L["Products.ExclTaxSuffix"];
                if (string.IsNullOrEmpty(formatStr))
                {
                    formatStr = "{0} excl tax";
                }
            }

            return string.Format(formatStr, currencyString);
        }
        #endregion

        #region 格式化租赁产品的价格（含租赁期）

        /// <summary>
        /// 格式化租赁产品的价格（含租赁期）
        /// </summary>
        /// <param name="product">产品</param>
        /// <param name="price">价格</param>
        /// <returns>带期间的租赁产品价格</returns>
        public async Task<string> FormatRentalProductPeriodAsync(decimal rentalPricePeriod, decimal rentalPriceLength, string price)
        {

            if (string.IsNullOrWhiteSpace(price))
            {
                return price;
            }

            var result = rentalPricePeriod switch
            {

                0 => string.Format(L["Products.Price.Rental.Days"], price, rentalPriceLength),
                10 => string.Format(L["Products.Price.Rental.Weeks"], price, rentalPriceLength),
                20 => string.Format(L["Products.Price.Rental.Months"], price, rentalPriceLength),
                30 => string.Format(L["Products.Price.Rental.Years"], price, rentalPriceLength),
                _ => throw new UserFriendlyException("Not supported rental period"),
            };
            return await Task.Run(() =>
            {
                return result;
            });
        }
        #endregion

        #region 格式化物流价格

        /// <summary>
        /// 格式化物流价格
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <returns>返回格式化物流价格</returns>
        public async Task<string> FormatShippingPriceAsync(decimal price, bool showCurrency)
        {
            var priceIncludesTax = TaxDisplayType == 0;
            return await FormatShippingPriceAsync(price, showCurrency, priceIncludesTax);
        }
        #endregion

        #region 格式化物流价格

        /// <summary>
        /// 格式化物流价格
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <param name="targetCurrency">目标货币</param>
        /// <param name="language">语言</param>
        /// <param name="priceIncludesTax">表示价格是否含税的值</param>
        /// <returns>返回格式化物流价格</returns>
        public async Task<string> FormatShippingPriceAsync(decimal price, bool showCurrency, bool priceIncludesTax)
        {
            // var showTax = _taxSettings.ShippingIsTaxable && _taxSettings.DisplayTaxSuffix;
            return await FormatShippingPriceAsync(price, showCurrency, priceIncludesTax, false);
        }
        #endregion

        #region 格式化物流价格

        /// <summary>
        /// 格式化物流价格
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <param name="targetCurrency">目标货币</param>
        /// <param name="language">语言</param>
        /// <param name="priceIncludesTax">表示价格是否含税的值</param>
        /// <param name="showTax">指示是否显示税后缀的值</param>
        /// <returns>返回格式化物流价格</returns>
        public async Task<string> FormatShippingPriceAsync(decimal price, bool showCurrency, bool priceIncludesTax, bool showTax)
        {
            return await FormatPriceAsync(price, showCurrency, priceIncludesTax, showTax);
        }
        #endregion

        #region 设置额外费用的支付方式

        /// <summary>
        /// 设置额外费用的支付方式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <returns>返回额外费用的支付方式</returns>
        public async Task<string> FormatPaymentMethodAdditionalFeeAsync(decimal price)
        {
            var priceIncludesTax = TaxDisplayType == 0;
            return await FormatPaymentMethodAdditionalFeeAsync(price, true, priceIncludesTax);
        }
        #endregion

        #region 设置额外费用的支付方式

        /// <summary>
        /// 设置额外费用的支付方式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <param name="targetCurrency">目标货币</param>
        /// <param name="language">语言</param>
        /// <param name="priceIncludesTax">表示价格是否含税的值</param>
        /// <returns>返回额外费用的支付方式</returns>
        public async Task<string> FormatPaymentMethodAdditionalFeeAsync(decimal price, bool showCurrency, bool priceIncludesTax)
        {
            // var showTax = _taxSettings.PaymentMethodAdditionalFeeIsTaxable && _taxSettings.DisplayTaxSuffix;
            return await FormatPaymentMethodAdditionalFeeAsync(price, showCurrency, priceIncludesTax, false);
        }
        #endregion

        #region 设置额外费用的支付方式

        /// <summary>
        /// 设置额外费用的支付方式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <param name="targetCurrency">目标货币</param>
        /// <param name="language">语言</param>
        /// <param name="priceIncludesTax">表示价格是否含税的值</param>
        /// <param name="showTax">指示是否显示税后缀的值</param>
        /// <returns>返回额外费用的支付方式</returns>
        public async Task<string> FormatPaymentMethodAdditionalFeeAsync(decimal price, bool showCurrency, bool priceIncludesTax, bool showTax)
        {
            return await FormatPriceAsync(price, showCurrency, priceIncludesTax, showTax);
        }
        #endregion

        #region 设置税率格式

        /// <summary>
        /// 设置税率格式
        /// </summary>
        /// <param name="taxRate">税率</param>
        /// <returns>格式化税率</returns>
        public async Task<string> FormatTaxRateAsync(int taxRate)
        {
            return await Task.Run(() =>
            {
                return taxRate.ToString("G29");
            });
        }
        #endregion

        #endregion

        #region Utilities

        #region 获取货币字符串

        /// <summary>
        /// 获取货币字符串
        /// </summary>
        /// <param name="amount">金额</param>
        /// <returns>不带汇率的货币字符串</returns>
        protected  string GetCurrencyString(decimal amount)
        {
            return  GetCurrencyString(amount, true);
        }
        #endregion

        #region 获取货币字符串

        /// <summary>
        /// 获取货币字符串
        /// </summary>
        /// <param name="amount">金额</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <returns>不带汇率的货币字符串</returns>
        protected string GetCurrencyString(decimal amount, bool showCurrency)
        {
            if (showCurrency) { return $"C {amount} (CNY)"; }
            else
            {
                return amount.ToString();
            }

        }
        #endregion

        #endregion
    }
}
