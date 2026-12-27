using System;
using System.ComponentModel;

namespace Demo
{
    public class Customer { public string Code { get; set; } public string Name { get; set; } }

    public class Product { public string Code { get; set; } public string Name { get; set; } public decimal Price { get; set; } }

    public class InvoiceLine
    {
        public InvoiceLine() { Quantity = 1; }
        public string Product { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class Invoice
    {
        public Invoice() { Date = DateTime.Today; Lines = new BindingList<InvoiceLine>(); }
        public string Number { get; set; }
        public DateTime Date { get; set; }
        public string Customer { get; set; }
        public BindingList<InvoiceLine> Lines { get; private set; }
    }
}
