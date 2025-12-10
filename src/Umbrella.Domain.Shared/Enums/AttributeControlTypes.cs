/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：属性控件类型的枚举
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200703
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Enums
* │　类    名：AttributeControlTypes
* └──────────────────────────────────────────────────────────────┘
*/
namespace Umbrella.Enums
{
    /// <summary>
    /// 属性控件类型的枚举
    /// </summary>
    public enum AttributeControlTypes
    {
        /// <summary>
        /// 下拉框
        /// </summary>
        DropdownList = 1,

        /// <summary>
        /// 单选组
        /// </summary>
        RadioList = 2,

        /// <summary>
        /// 复选框
        /// </summary>
        Checkboxes = 3,

        /// <summary>
        /// 文本输入框
        /// </summary>
        TextBox = 4,

        /// <summary>
        /// 多文本输入框
        /// </summary>
        MultilineTextbox = 10,

        /// <summary>
        /// 时间控件
        /// </summary>
        Datepicker = 20,

        /// <summary>
        /// 上传控件
        /// </summary>
        FileUpload = 30,

        /// <summary>
        /// 颜色选择器
        /// </summary>
        ColorSquares = 40,

        /// <summary>
        /// 图形块
        /// </summary>
        ImageSquares = 45,

        /// <summary>
        /// 只读复选框
        /// </summary>
        ReadonlyCheckboxes = 64,
    }
}
