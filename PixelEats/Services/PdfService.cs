using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PixelEats.Models;

namespace PixelEats.Services
{
    public class PdfService
    {
        public byte[] GenerateReceipt(Order order)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor("#24123B"));

                    page.Header().Element(c => BuildHeader(c, "Receipt", "Official PixelEats payment receipt"));

                    page.Content().Column(col =>
                    {
                        col.Spacing(18);

                        col.Item().Element(c => BuildInfoBox(c, order));

                        col.Item().Text("Order Items")
                            .FontSize(18)
                            .Bold()
                            .FontColor("#24123B");

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                HeaderCell(header.Cell(), "Menu");
                                HeaderCell(header.Cell(), "Qty");
                                HeaderCell(header.Cell(), "Customization");
                                HeaderCell(header.Cell(), "Total");
                            });

                            foreach (var item in order.OrderItems)
                            {
                                BodyCell(table.Cell(), item.MenuItemName);
                                BodyCell(table.Cell(), item.Quantity.ToString());
                                BodyCell(table.Cell(), item.Customization);
                                BodyCell(table.Cell(), $"₺{item.LineTotal:0.00}");
                            }
                        });

                        col.Item().AlignRight().Element(c =>
                        {
                            c.Width(230)
                             .Background("#FFF1F8")
                             .Padding(18)
                             .Column(total =>
                             {
                                 total.Spacing(6);

                                 total.Item().Text("Total Payment")
                                     .FontSize(12)
                                     .Bold()
                                     .FontColor("#7E39F5");

                                 total.Item().Text($"₺{order.TotalPrice:0.00}")
                                     .FontSize(28)
                                     .Bold()
                                     .FontColor("#FF3F96");
                             });
                        });

                        col.Item().Element(c => BuildThankYou(c));
                    });

                    page.Footer().Element(BuildFooter);
                });
            }).GeneratePdf();
        }

        public byte[] GenerateAgreement(Order order)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor("#24123B"));

                    page.Header().Element(c => BuildHeader(c, "Order Agreement", "Dynamic order agreement document"));

                    page.Content().Column(col =>
                    {
                        col.Spacing(18);

                        col.Item().Element(c => BuildInfoBox(c, order));

                        col.Item().Text("Purchased Menu Packages")
                            .FontSize(18)
                            .Bold()
                            .FontColor("#24123B");

                        foreach (var item in order.OrderItems)
                        {
                            col.Item()
                                .Background("#FFF7FB")
                                .Padding(14)
                                .Column(box =>
                                {
                                    box.Spacing(5);

                                    box.Item().Text(item.MenuItemName)
                                        .FontSize(14)
                                        .Bold()
                                        .FontColor("#24123B");

                                    box.Item().Text($"Quantity: {item.Quantity}");
                                    box.Item().Text($"Customization: {item.Customization}");
                                    box.Item().Text($"Line Total: ₺{item.LineTotal:0.00}")
                                        .Bold()
                                        .FontColor("#FF3F96");
                                });
                        }

                        col.Item().Element(c =>
                        {
                            c.Background("#F3E8FF")
                             .Padding(18)
                             .Column(box =>
                             {
                                 box.Spacing(8);

                                 box.Item().Text("Agreement Terms")
                                     .FontSize(18)
                                     .Bold()
                                     .FontColor("#7E39F5");

                                 box.Item().Text("This document confirms that the customer successfully completed the order through the PixelEats platform.");

                                 box.Item().Text("The customer accepts the selected menu package, customization preferences, simulated payment process and order conditions.");

                                 box.Item().Text("This document is generated dynamically and includes order-specific data.");
                             });
                        });

                        col.Item().AlignRight().Element(c =>
                        {
                            c.Width(250)
                             .Background("#FFF1F8")
                             .Padding(18)
                             .Column(total =>
                             {
                                 total.Spacing(6);

                                 total.Item().Text("Total Payment")
                                     .FontSize(12)
                                     .Bold()
                                     .FontColor("#7E39F5");

                                 total.Item().Text($"₺{order.TotalPrice:0.00}")
                                     .FontSize(28)
                                     .Bold()
                                     .FontColor("#FF3F96");
                             });
                        });

                        col.Item().PaddingTop(20).Row(row =>
                        {
                            row.RelativeItem().Column(sig =>
                            {
                                sig.Item().Text("Customer Signature")
                                    .Bold()
                                    .FontColor("#24123B");

                                sig.Item().PaddingTop(25).LineHorizontal(1);
                            });

                            row.ConstantItem(40);

                            row.RelativeItem().Column(sig =>
                            {
                                sig.Item().Text("PixelEats Approval")
                                    .Bold()
                                    .FontColor("#24123B");

                                sig.Item().PaddingTop(25).Text("Approved ✔")
                                    .Bold()
                                    .FontColor("#22A06B");
                            });
                        });
                    });

                    page.Footer().Element(BuildFooter);
                });
            }).GeneratePdf();
        }

        private static void BuildHeader(IContainer container, string title, string subtitle)
        {
            container
                .Background("#7E39F5")
                .Padding(22)
                .Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("🍔 PixelEats")
                            .FontSize(26)
                            .Bold()
                            .FontColor(Colors.White);

                        col.Item().Text(subtitle)
                            .FontSize(11)
                            .FontColor("#FFE6F3");
                    });

                    row.ConstantItem(190)
                        .AlignRight()
                        .Column(col =>
                        {
                            col.Item().AlignRight().Text(title)
                                .FontSize(24)
                                .Bold()
                                .FontColor(Colors.White);

                            col.Item().AlignRight().Text(DateTime.Now.ToString("dd.MM.yyyy HH:mm"))
                                .FontSize(10)
                                .FontColor("#FFE6F3");
                        });
                });
        }

        private static void BuildInfoBox(IContainer container, Order order)
        {
            container
                .Background("#FFF1F8")
                .Padding(18)
                .Column(col =>
                {
                    col.Spacing(8);

                    col.Item().Text("Order Information")
                        .FontSize(18)
                        .Bold()
                        .FontColor("#7E39F5");

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text($"Order ID: #{order.Id}");
                        row.RelativeItem().Text($"Status: {order.Status}");
                    });

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text($"Customer: {order.UserEmail}");
                        row.RelativeItem().Text($"Date: {order.CreatedAt:dd.MM.yyyy HH:mm}");
                    });
                });
        }

        private static void BuildThankYou(IContainer container)
        {
            container
                .Background("#F3E8FF")
                .Padding(16)
                .AlignCenter()
                .Text("Thank you for choosing PixelEats! Your perfect meal is on its way.")
                .FontSize(13)
                .Bold()
                .FontColor("#7E39F5");
        }

        private static void BuildFooter(IContainer container)
        {
            container
                .AlignCenter()
                .Text("PixelEats • Flavor delivered with pixels • Generated dynamically")
                .FontSize(10)
                .FontColor("#7B6D95");
        }

        private static void HeaderCell(IContainer cell, string text)
        {
            cell.Background("#24123B")
                .Padding(8)
                .Text(text)
                .Bold()
                .FontColor(Colors.White);
        }

        private static void BodyCell(IContainer cell, string text)
        {
            cell.BorderBottom(1)
                .BorderColor("#EFE3FF")
                .Padding(8)
                .Text(text);
        }
    }
}