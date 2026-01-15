using MiniSupermarket.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("InvoiceDetail")]
public class InvoiceDetail
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // bắt buộc
    public int InvoiceDetailID { get; set; }

    [ForeignKey("Invoice")]
    public int InvoiceID { get; set; }

    [ForeignKey("Product")]
    public int ProductID { get; set; }

    public int Quantity { get; set; }
    public decimal? Price { get; set; }

    public Invoice Invoice { get; set; }
    public Product Product { get; set; }

    [NotMapped]
    public decimal LineTotal => Quantity * (Price ?? 0);
}




