using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace LapShop.Models;

public partial class TbCategory
{
    public TbCategory()
    {
        TbItems = new HashSet<TbItem>(); 
    }

    [ValidateNever]
    public int CategoryId { get; set; }
    [Required(ErrorMessage ="Please enter Category name")]
    public string? CategoryName { get; set; }
    [ValidateNever]
    public string? CreatedBy { get; set; }
    [ValidateNever]
    public DateTime CreatedDate { get; set; }

    public int CurrentState { get; set; }
    [ValidateNever]
    public string? ImageName { get; set; } 

    public bool ShowInHomePage { get; set; } = false;

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<TbItem> TbItems { get; set; } = new List<TbItem>();
}
