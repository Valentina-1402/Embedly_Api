using OfficeOpenXml;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Exceptions;

namespace VirtualAccountPortal.Infrastructure.Helper
{
    public class ExcelHelper
    {
        public static List<AccountGenerated> ConvertIFormFileToObject(IFormFile excelFile)
        {
            List<AccountGenerated> result = new List<AccountGenerated>();

            using (var stream = new MemoryStream())
            {
                excelFile.CopyTo(stream);
                using (var package = new ExcelPackage(stream))
                {
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    var worksheet = package.Workbook.Worksheets[0]; // Assuming data is in the first sheet

                    // Check if the worksheet is not null and has at least one row of data
                    if (worksheet != null && worksheet.Dimension?.Rows > 1)
                    {
                        // Loop through rows starting from 2nd row (assuming the first row is header)
                        for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                        {
                            // Check if all columns in the current row are null or empty
                            if (worksheet.Cells[row, 1, row, worksheet.Dimension.End.Column].All(c => string.IsNullOrWhiteSpace(c.Text)))
                            {
                                // Exit the loop if an empty row is encountered
                                break;
                            }

                            AccountGenerated obj = new()
                            {
                                Name = worksheet.Cells[row, 1].Value?.ToString(),
                                PhoneNumber = worksheet.Cells[row, 2].Value?.ToString(),
                                EmailAddress = worksheet.Cells[row, 3].Value?.ToString(),
                                Prefix = worksheet.Cells[row, 4].Value?.ToString(),
                                // Add other property assignments as needed
                            };

                            result.Add(obj);
                        }
                    }
                    else
                    {
                        // No data found, you can handle this situation as needed
                        // For example, you might throw an exception or log a message
                        throw new CustomException("No data found in the Excel file.");
                    }
                }
            }

            return result;
        }
    }
}