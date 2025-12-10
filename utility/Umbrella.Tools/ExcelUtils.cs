using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Tools
{
    /// <summary>
    /// Excel 工具类 (基于 NPOI)
    /// </summary>
    public static class ExcelUtils
    {
        /// <summary>
        /// 将列表以 Excel 文件形式输出到响应流
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="response">HTTP 响应</param>
        /// <param name="filename">文件名</param>
        /// <param name="sheetName">sheet 名称</param>
        /// <param name="data">要导出的数据列表</param>
        public static async Task WriteAsync<T>(HttpResponse response, string filename, string sheetName, List<T> data)
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet(sheetName ?? "Sheet1");

            // 自动生成表头
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            IRow headerRow = sheet.CreateRow(0);
            for (int i = 0; i < props.Length; i++)
            {
                headerRow.CreateCell(i).SetCellValue(props[i].Name);
            }

            // 写入数据
            for (int rowIndex = 0; rowIndex < data.Count; rowIndex++)
            {
                IRow row = sheet.CreateRow(rowIndex + 1);
                var item = data[rowIndex];
                for (int colIndex = 0; colIndex < props.Length; colIndex++)
                {
                    object value = props[colIndex].GetValue(item);
                    row.CreateCell(colIndex).SetCellValue(value?.ToString() ?? "");
                }
            }

            // 自动列宽（最长匹配）
            for (int i = 0; i < props.Length; i++)
            {
                sheet.AutoSizeColumn(i);
                var width = sheet.GetColumnWidth(i);
                if (width > 255 * 256)
                    sheet.SetColumnWidth(i, 255 * 256);
            }

            // 输出响应
            response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            var encodedFilename = Uri.EscapeDataString(filename);
            response.Headers.Append("Content-Disposition", $"attachment; filename={encodedFilename}");

            using (var memoryStream = new MemoryStream())
            {
                workbook.Write(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
                await memoryStream.CopyToAsync(response.Body);
            }

            await response.Body.FlushAsync();
        }

        /// <summary>
        /// 从上传的 Excel 文件读取数据为对象列表
        /// </summary>
        /// <typeparam name="T">目标类型</typeparam>
        /// <param name="file">上传的文件</param>
        /// <returns>反序列化的数据列表</returns>
        public static async Task<List<T>> ReadAsync<T>(IFormFile file) where T : new()
        {
            var list = new List<T>();

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                stream.Position = 0;

                IWorkbook workbook = file.FileName.EndsWith(".xls")
                    ? new HSSFWorkbook(stream) // 兼容 xls
                    : new XSSFWorkbook(stream); // xlsx

                ISheet sheet = workbook.GetSheetAt(0);
                if (sheet == null) return list;

                // 第一行是标题
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;
                var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                // 读取每一行
                for (int i = 1; i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    T obj = new T();
                    for (int j = 0; j < cellCount && j < props.Length; j++)
                    {
                        var cell = row.GetCell(j);
                        string value = cell?.ToString() ?? "";
                        var prop = props[j];
                        if (!string.IsNullOrEmpty(value))
                        {
                            object converted = Convert.ChangeType(value, prop.PropertyType);
                            prop.SetValue(obj, converted);
                        }
                    }
                    list.Add(obj);
                }
            }

            return list;
        }
    }
}
