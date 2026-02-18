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

namespace Myrsik.Services
{
    public class WordService 
    {
        public static byte[] FillDocument(byte[] documentContents, Order order, Customer customer)
        {
            using (var stream = new MemoryStream())
            {
                stream.Write(documentContents, 0, documentContents.Length);
                using (var document = WordprocessingDocument.Open(stream, true))
                {
                    var doc = document.MainDocumentPart.Document;

                    foreach (var text in doc.Body.Descendants<Text>())
                    {
                        text.ReplaceTextValue("SHORTID", order.ShortId.ToString());
                        text.ReplaceTextValue(nameof(customer.FirstName).ToUpper(), customer.FirstName);
                        text.ReplaceTextValue(nameof(customer.LastName).ToUpper(), customer.LastName);
                        text.ReplaceTextValue(nameof(customer.MiddleName).ToUpper(), customer.MiddleName);
                        //text.ReplaceTextValue(nameof(customer.Address).ToUpper(), customer.Address);
                        text.ReplaceTextValue(nameof(customer.PassportIssueDate).ToUpper(), customer.PassportIssueDate.ToString("dd.MM.yyyy"));
                        text.ReplaceTextValue(nameof(customer.PassportIssuedBy).ToUpper(), customer.PassportIssuedBy);
                        text.ReplaceTextValue(nameof(customer.PassportNo).ToUpper(), customer.PassportNo.ToUpperInvariant());
                        text.ReplaceTextValue(nameof(customer.PersonalNumber).ToUpper(), customer.PersonalNumber.ToUpperInvariant());
                        text.ReplaceTextValue(nameof(customer.SecondaryPhone).ToUpper(), customer.SecondaryPhone != customer.Phone ? customer.SecondaryPhone.FormatPhoneNumber() : "");
                        text.ReplaceTextValue(nameof(customer.Phone).ToUpper(), customer.Phone.FormatPhoneNumber());
                        text.ReplaceTextValue("DATENOW", DateTime.Now.ToString("dd.MM.yyyy"));
                        text.ReplaceTextValue("TOTALSUM", order.Items.Sum(or => or.Intervals.Sum(period => period.Price)).ToString());


                        if (text.Text.Contains(nameof(customer.Address).ToUpper()))
                        {
                            var lineBreaks = new string[] { Environment.NewLine, "\r\n", "\n" };
                            var addressLines = customer.Address.TrimEnd().Split(lineBreaks, StringSplitOptions.None);
                            foreach (var line in addressLines)
                            {
                                text.Parent.Append(new Text(line));
                                text.Parent.Append(new Break());
                            }

                            text.Remove();
                        }
                        
                    }

                    var table = doc.Body.ChildElements.FirstOrDefault(x => x is Table);

                    var totalRow = table.Descendants<TableRow>().LastOrDefault();
                    totalRow.Remove();

                    var tr = table.Descendants<TableRow>().LastOrDefault();
                    tr.Remove();

                    foreach (var item in order.Items)
                    {
                        tr = new TableRow();
                        table.Append(tr);

                        var tc = new TableCell();
                        //tc.Append(new Paragraph(new Run(new Text(item.Product.Name)) ));
                        Run run = new Run();
                        tc.Append(new Paragraph(run));
                        RunProperties runProperties = run.AppendChild(new RunProperties());
                        Bold bold = new Bold() { Val = OnOffValue.FromBoolean(true) };
                        runProperties.AppendChild(bold);
                        run.AppendChild(new Text(item.Product.Name));

                        tc.Append(new Paragraph(new Run(new Text(item.Product.Bundle))));
                        tc.Append(new Paragraph(new Run(new Text(""))));
                        tr.Append(tc);

                        tc = new TableCell();
                        tc.Append(new Paragraph(new Run(new Text(item.Intervals.Sum(x => x.Price).ToString()))));
                        tr.Append(tc);

                        tc = new TableCell(); var period = item.Intervals.Sum(x => x.Period);
                        tc.Append(new Paragraph(new Run(new Text(String.Format("{0} {1}", period, item.Intervals.FirstOrDefault().NormalizeTitle(period)) ))));
                        tc.Append(new Paragraph(new Run(new Text(String.Format("До {0}", item.ExpirationDate.ToString("dd.MM.yyyy"))))));
                        tr.Append(tc);

                        tc = new TableCell();
                        tc.Append(new Paragraph(new Run(new Text(item.Product.GuaranteePrice.ToString()))));
                        tr.Append(tc);

                        //tc = new TableCell();
                        //tc.Append(new Paragraph(new Run(new Text(""))));
                        //tr.Append(tc);
                    }

                    if (order.Items.Count > 1)
                    {
                        table.Append(totalRow);
                    }
                    doc.Save();
                }

                return stream.ToArray();
            }
        }
    }

    

    public static class OpenXmlTextExtensions
    {
        public static void ReplaceTextValue(this OpenXmlLeafTextElement node, string text, string value)
        {
            if (node.Text.Contains(text))
            {
                node.Text = node.Text.Replace(text, value);
            }
        }
    }
}


