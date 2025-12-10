using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    public interface IPriceFormatter : IApplicationService
    {
        /// <summary>
        /// 设置价格格式
        /// </summary>
        /// <param name="price">价格</param>
        /// <returns>返回格式后价格.</returns>
        Task<string> FormatPriceAsync(decimal price);

        /// <summary>
        /// 设置价格格式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <param name="targetCurrency">目标货币</param>
        /// <returns>返回格式后价格.</returns>
        Task<string> FormatPriceAsync(decimal price, bool showCurrency);

        /// <summary>
        /// 设置价格格式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <param name="priceIncludesTax">表示价格是否含税的值</param>
        /// <returns>返回格式后价格</returns>
        Task<string> FormatPriceAsync(decimal price, bool showCurrency, bool priceIncludesTax);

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
        Task<string> FormatPriceAsync(decimal price, bool showCurrency,bool priceIncludesTax, bool showTax);


        /// <summary>
        /// 格式化物流价格
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <returns>返回格式化物流价格</returns>
        Task<string> FormatShippingPriceAsync(decimal price, bool showCurrency);

        /// <summary>
        /// 格式化物流价格
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <param name="targetCurrency">目标货币</param>
        /// <param name="language">语言</param>
        /// <param name="priceIncludesTax">表示价格是否含税的值</param>
        /// <returns>返回格式化物流价格</returns>
        Task<string> FormatShippingPriceAsync(decimal price, bool showCurrency, bool priceIncludesTax);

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
        Task<string> FormatShippingPriceAsync(decimal price, bool showCurrency,bool priceIncludesTax, bool showTax);

        /// <summary>
        /// 设置额外费用的支付方式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <returns>返回额外费用的支付方式</returns>
        Task<string> FormatPaymentMethodAdditionalFeeAsync(decimal price);

        /// <summary>
        /// 设置额外费用的支付方式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">显示货币的值</param>
        /// <param name="priceIncludesTax">表示价格是否含税的值</param>
        /// <returns>返回额外费用的支付方式</returns>
        Task<string> FormatPaymentMethodAdditionalFeeAsync(decimal price, bool showCurrency, bool priceIncludesTax);

        /// <summary>
        /// 设置额外费用的支付方式
        /// </summary>
        /// <param name="price">价格</param>
        /// <param name="showCurrency">指示是否显示货币的值</param>
        /// <param name="priceIncludesTax">表示价格是否含税的值</param>
        /// <param name="showTax">指示是否显示税后缀的值</param>
        /// <returns>返回额外费用的支付方式</returns>
        Task<string> FormatPaymentMethodAdditionalFeeAsync(decimal price, bool showCurrency,bool priceIncludesTax, bool showTax);

        /// <summary>
        /// 设置税率格式
        /// </summary>
        /// <param name="taxRate">税率</param>
        /// <returns>格式化税率</returns>
        Task<string> FormatTaxRateAsync(int taxRate);

    }
}
