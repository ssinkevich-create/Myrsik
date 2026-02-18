using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Myrsik.Data;
using Myrsik.Data.Models;
using DocumentFormat.OpenXml;
using Myrsik.Data.Extensions;
using DocumentFormat.OpenXml.Spreadsheet;
using Myrsik.Common;

namespace Myrsik.Services
{
    public class ExcelService
    {
        public static byte[] FillDocument(List<OrderReportRow> dataRows)
        {
            using (var stream = new MemoryStream())
            {
                using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook, true))
                {
                    WorkbookPart workbookpart = document.AddWorkbookPart();
                    workbookpart.Workbook = new Workbook();

                    // Add a WorksheetPart to the WorkbookPart.
                    WorksheetPart worksheetPart = workbookpart.AddNewPart<WorksheetPart>();
                    var sheetData = new SheetData();
                    worksheetPart.Worksheet = new Worksheet(sheetData);

                    // Add Sheets to the Workbook.
                    Sheets sheets = document.WorkbookPart.Workbook.AppendChild<Sheets>(new Sheets());

                    // Append a new worksheet and associate it with the workbook.
                    Sheet sheet = new Sheet()
                    {
                        Id = document.WorkbookPart.
                        GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Report"
                    };
                    sheets.Append(sheet);


                    for (var i = 0; i < dataRows.Count; i++)
                    {
                        var index = (i + 1).ToString(); uint rowIndex = (uint)(i + 1);
                        Row row = new Row() { RowIndex = rowIndex };
                        Cell header1 = new Cell() { CellReference = "A" + index, CellValue = new CellValue(dataRows[i].CreatedDate.ToString("dd.MM.yyyy")), DataType = CellValues.String };
                        row.Append(header1);
                        Cell header2 = new Cell() { CellReference = "B" + index, CellValue = new CellValue(dataRows[i].Type), DataType = CellValues.String };
                        row.Append(header2);
                        Cell header3 = new Cell() { CellReference = "C" + index, CellValue = new CellValue(dataRows[i].ProductName), DataType = CellValues.String };
                        row.Append(header3);
                        Cell header4 = new Cell() { CellReference = "D" + index, CellValue = new CellValue(dataRows[i].Period), DataType = CellValues.String };
                        row.Append(header4);
                        Cell header5 = new Cell() { CellReference = "E" + index, CellValue = new CellValue(dataRows[i].Sum.ToString()), DataType = CellValues.Number };
                        row.Append(header5);

                        sheetData.Append(row);
                    }

                    if (dataRows.Count > 0)
                    {
                        uint rowIndex = (uint)(dataRows.Count + 1);
                        Row row = new Row() { RowIndex = rowIndex };
                        Cell header4 = new Cell() { CellReference = "С" + rowIndex.ToString(), CellValue = new CellValue("Итого:"), DataType = CellValues.String };
                        row.Append(header4);
                        Cell header5 = new Cell() { CellReference = "E" + rowIndex.ToString(), CellValue = new CellValue(dataRows.Sum(x => x.Sum).ToString()), DataType = CellValues.Number };
                        row.Append(header5);
                        sheetData.Append(row);
                    }

                    workbookpart.Workbook.Save();

                    // Close the document.
                    document.Close();
                }

                return stream.ToArray();
            }
        }

        public static byte[] FillDocument(List<ProductReportRow> dataRows)
        {
            using (var stream = new MemoryStream())
            {
                using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook, true))
                {
                    WorkbookPart workbookpart = document.AddWorkbookPart();
                    workbookpart.Workbook = new Workbook();

                    // Add a WorksheetPart to the WorkbookPart.
                    WorksheetPart worksheetPart = workbookpart.AddNewPart<WorksheetPart>();
                    var sheetData = new SheetData();
                    worksheetPart.Worksheet = new Worksheet(sheetData);

                    // Add Sheets to the Workbook.
                    Sheets sheets = document.WorkbookPart.Workbook.AppendChild<Sheets>(new Sheets());

                    // Append a new worksheet and associate it with the workbook.
                    Sheet sheet = new Sheet()
                    {
                        Id = document.WorkbookPart.
                        GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Product_Report"
                    };
                    sheets.Append(sheet);


                    for (var i = 0; i < dataRows.Count; i++)
                    {
                        var index = (i + 1).ToString(); uint rowIndex = (uint)(i + 1);
                        Row row = new Row() { RowIndex = rowIndex };
                        Cell header1 = new Cell() { CellReference = "A" + index, CellValue = new CellValue(dataRows[i].Category), DataType = CellValues.String };
                        row.Append(header1);
                        Cell header2 = new Cell() { CellReference = "B" + index, CellValue = new CellValue(dataRows[i].ProductId), DataType = CellValues.String };
                        row.Append(header2);
                        Cell header3 = new Cell() { CellReference = "C" + index, CellValue = new CellValue(dataRows[i].ProductUrl), DataType = CellValues.String };
                        row.Append(header3);
                        Cell header4 = new Cell() { CellReference = "D" + index, CellValue = new CellValue(dataRows[i].ProductName), DataType = CellValues.String };
                        row.Append(header4);
                        Cell header5 = new Cell() { CellReference = "E" + index, CellValue = new CellValue(dataRows[i].Interval), DataType = CellValues.String };
                        row.Append(header5);
                        Cell header6 = new Cell() { CellReference = "F" + index, CellValue = new CellValue(dataRows[i].Sum.ToString()), DataType = CellValues.Number };
                        row.Append(header6);

                        //var hyperlink = new DocumentFormat.OpenXml.Spreadsheet.Hyperlink();
                        //hyperlink.Reference = "C" + index;
                        //hyperlink.Id = "hyperlink" + hyperlink.Reference;
                        ////hyperlinks.Append(hyperlink);

                        //worksheetPart.Worksheet.Append(hyperlink);
                        //worksheetPart.AddHyperlinkRelationship(new System.Uri(dataRows[i].ProductUrl, System.UriKind.Absolute), true, hyperlink.Id);
                        sheetData.Append(row);
                    }

                    
                    uint lastRowIndex = (uint)(dataRows.Count + 1);
                    Row lastRow = new Row() { RowIndex = lastRowIndex };
                    lastRow.Append(new Cell() { CellReference = "A" + lastRowIndex.ToString(), CellValue = new CellValue(""), DataType = CellValues.String });
                    lastRow.Append(new Cell() { CellReference = "B" + lastRowIndex.ToString(), CellValue = new CellValue(""), DataType = CellValues.String });
                    lastRow.Append(new Cell() { CellReference = "C" + lastRowIndex.ToString(), CellValue = new CellValue(""), DataType = CellValues.String });
                    lastRow.Append(new Cell() { CellReference = "D" + lastRowIndex.ToString(), CellValue = new CellValue("Итого:"), DataType = CellValues.String });
                    lastRow.Append(new Cell() { CellReference = "F" + lastRowIndex.ToString(), CellValue = new CellValue(dataRows.Sum(x => x.Sum).ToString()), DataType = CellValues.Number });

                    sheetData.Append(lastRow);

                    workbookpart.Workbook.Save();

                    // Close the document.
                    document.Close();
                }

                return stream.ToArray();
            }
        }

        public static byte[] FillDocument(List<ProductOverviewRow> dataRows)
        {
            using (var stream = new MemoryStream())
            {
                using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook, true))
                {
                    WorkbookPart workbookpart = document.AddWorkbookPart();
                    workbookpart.Workbook = new Workbook();

                    // Add a WorksheetPart to the WorkbookPart.
                    WorksheetPart worksheetPart = workbookpart.AddNewPart<WorksheetPart>();
                    var sheetData = new SheetData();
                    worksheetPart.Worksheet = new Worksheet(sheetData);

                    // Add Sheets to the Workbook.
                    Sheets sheets = document.WorkbookPart.Workbook.AppendChild<Sheets>(new Sheets());

                    // Append a new worksheet and associate it with the workbook.
                    Sheet sheet = new Sheet()
                    {
                        Id = document.WorkbookPart.
                        GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Overview_Report"
                    };
                    sheets.Append(sheet);


                    for (var i = 0; i < dataRows.Count; i++)
                    {
                        var index = (i + 1).ToString(); uint rowIndex = (uint)(i + 1);
                        Row row = new Row() { RowIndex = rowIndex };
                        Cell header1 = new Cell() { CellReference = "A" + index, CellValue = new CellValue(dataRows[i].Category), DataType = CellValues.String };
                        row.Append(header1);
                        Cell header2 = new Cell() { CellReference = "B" + index, CellValue = new CellValue(dataRows[i].ProductName), DataType = CellValues.String };
                        row.Append(header2);
                        Cell header3 = new Cell() { CellReference = "C" + index, CellValue = new CellValue(dataRows[i].Count.ToString()), DataType = CellValues.Number };
                        row.Append(header3);
                        Cell header4 = new Cell() { CellReference = "D" + index, CellValue = new CellValue(), DataType = CellValues.Number };
                        row.Append(header4);
                        Cell header5 = new Cell() { CellReference = "E" + index, CellValue = new CellValue(dataRows[i].ProductImage), DataType = CellValues.String };
                        row.Append(header5);
                        Cell header6 = new Cell() { CellReference = "F" + index, CellValue = new CellValue(dataRows[i].ProductUrl), DataType = CellValues.String };
                        row.Append(header6);

                        //var hyperlink = new DocumentFormat.OpenXml.Spreadsheet.Hyperlink();
                        //hyperlink.Reference = "C" + index;
                        //hyperlink.Id = "hyperlink" + hyperlink.Reference;
                        ////hyperlinks.Append(hyperlink);

                        //worksheetPart.Worksheet.Append(hyperlink);
                        //worksheetPart.AddHyperlinkRelationship(new System.Uri(dataRows[i].ProductUrl, System.UriKind.Absolute), true, hyperlink.Id);
                        sheetData.Append(row);
                    }


                    uint lastRowIndex = (uint)(dataRows.Count + 1);
                    Row lastRow = new Row() { RowIndex = lastRowIndex };
                    lastRow.Append(new Cell() { CellReference = "A" + lastRowIndex.ToString(), CellValue = new CellValue(""), DataType = CellValues.String });
                    lastRow.Append(new Cell() { CellReference = "B" + lastRowIndex.ToString(), CellValue = new CellValue("Итого:"), DataType = CellValues.String });
                    lastRow.Append(new Cell() { CellReference = "C" + lastRowIndex.ToString(), CellValue = new CellValue(""), DataType = CellValues.String });
                    lastRow.Append(new Cell() { CellReference = "D" + lastRowIndex.ToString(), CellValue = new CellValue(""), DataType = CellValues.String });
                    lastRow.Append(new Cell() { CellReference = "F" + lastRowIndex.ToString(), CellValue = new CellValue(), DataType = CellValues.Number });

                    sheetData.Append(lastRow);

                    workbookpart.Workbook.Save();

                    // Close the document.
                    document.Close();
                }

                return stream.ToArray();
            }
        }

        public static byte[] FillDocument(List<ProductPriceRow> dataRows)
        {
            using (var stream = new MemoryStream())
            {
                using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook, true))
                {
                    WorkbookPart workbookpart = document.AddWorkbookPart();
                    workbookpart.Workbook = new Workbook();

                    // Add a WorksheetPart to the WorkbookPart.
                    WorksheetPart worksheetPart = workbookpart.AddNewPart<WorksheetPart>();
                    var sheetData = new SheetData();
                    worksheetPart.Worksheet = new Worksheet(sheetData);

                    // Add Sheets to the Workbook.
                    Sheets sheets = document.WorkbookPart.Workbook.AppendChild<Sheets>(new Sheets());

                    // Append a new worksheet and associate it with the workbook.
                    Sheet sheet = new Sheet()
                    {
                        Id = document.WorkbookPart.
                        GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Product_Prices"
                    };
                    sheets.Append(sheet);
                    
                    Row headerRow = new Row() { RowIndex = 1 };
                    var cellHeader = new Cell() { CellReference = "A1", CellValue = new CellValue("Категория"), DataType = CellValues.String };
                    headerRow.Append(cellHeader);
                    cellHeader = new Cell() { CellReference = "B1", CellValue = new CellValue("Название"), DataType = CellValues.String };
                    headerRow.Append(cellHeader);
                    cellHeader = new Cell() { CellReference = "C1", CellValue = new CellValue("Количество"), DataType = CellValues.String };
                    headerRow.Append(cellHeader);

                    var headers = dataRows.SelectMany(p => p.Prices.Keys).Distinct().ToList();
                    foreach (var item in headers)
                    {
                        var column = (char)((int)'D' + headers.IndexOf(item));
                        Cell header5 = new Cell() { CellReference = column.ToString() + "1", CellValue = new CellValue(item), DataType = CellValues.String };
                        headerRow.Append(header5);
                    }

                    sheetData.Append(headerRow);
                    

                    for (var i = 0; i < dataRows.Count; i++)
                    {
                        var index = (i + 2).ToString();
                        uint rowIndex = (uint)(i + 2);
                        Row row = new Row() { RowIndex = rowIndex };
                        Cell header1 = new Cell() { CellReference = "A" + index, CellValue = new CellValue(dataRows[i].Category), DataType = CellValues.String };
                        row.Append(header1);
                        Cell header2 = new Cell() { CellReference = "B" + index, CellValue = new CellValue(dataRows[i].ProductName), DataType = CellValues.String };
                        row.Append(header2);
                        Cell header3 = new Cell() { CellReference = "C" + index, CellValue = new CellValue(dataRows[i].Count.ToString()), DataType = CellValues.Number };
                        row.Append(header3);
                        

                        var prices = dataRows[i].Prices;
                        foreach (var item in headers)
                        {
                            var column = (char)((int)'D' + headers.IndexOf(item));
                            Cell header5;
                            if (prices.ContainsKey(item))
                            {
                                header5 = new Cell() { CellReference = column.ToString() + index, CellValue = new CellValue(prices[item]), DataType = CellValues.Number };

                            }
                            else
                            {
                                header5 = new Cell() { CellReference = column.ToString() + index, CellValue = new CellValue(""), DataType = CellValues.String };
                            }
                            
                            row.Append(header5);
                        }

                        //var hyperlink = new DocumentFormat.OpenXml.Spreadsheet.Hyperlink();
                        //hyperlink.Reference = "C" + index;
                        //hyperlink.Id = "hyperlink" + hyperlink.Reference;
                        ////hyperlinks.Append(hyperlink);

                        //worksheetPart.Worksheet.Append(hyperlink);
                        //worksheetPart.AddHyperlinkRelationship(new System.Uri(dataRows[i].ProductUrl, System.UriKind.Absolute), true, hyperlink.Id);
                        sheetData.Append(row);
                    }


                    workbookpart.Workbook.Save();

                    // Close the document.
                    document.Close();
                }

                return stream.ToArray();
            }
        }

        public static IEnumerable<ProductPriceRow> ImportPrices(Stream stream)
        {
            using (var document = SpreadsheetDocument.Open(stream, false))
            {
                var workbookpart = document.WorkbookPart;

                WorksheetPart worksheetPart = workbookpart.WorksheetParts.First();
                SheetData sheetData = worksheetPart.Worksheet.Elements<SheetData>().First();
                

                var headers = sheetData.Elements<Row>().First().Elements<Cell>().Skip(3).Select(cell => ExcelHelpers.GetCellValue(workbookpart, cell)).ToList();

                foreach (Row r in sheetData.Elements<Row>().Skip(1))
                {
                    var productName = ExcelHelpers.GetCellValue(workbookpart, r.Elements<Cell>().Skip(1).First());
                    if (String.IsNullOrWhiteSpace(productName))
                        continue;

                    var priceValues = r.Elements<Cell>().Skip(3).Select(cell => ExcelHelpers.GetCellValue(workbookpart, cell)).ToList();
                    var prices = new Dictionary<string, string>();

                    for (var i = 0; i < headers.Count; i++)
                    {
                        if (!String.IsNullOrEmpty(headers[i]) && priceValues.Count > i && !String.IsNullOrEmpty(priceValues[i]))
                        {
                            prices.Add(headers[i], priceValues[i]);
                        }
                    }

                    yield return new ProductPriceRow() { ProductName = productName, Prices = prices };
                }
            }
        }
    }
}


