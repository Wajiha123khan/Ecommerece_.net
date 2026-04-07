namespace AspnetCoreMvcFull.DTOs.Category;

public class CreateCategoryDto

{
    public string Name {get; set;} = string.Empty;
    public string Slug {get; set;} = string.Empty;
    public string? Description  {get; set;} 
    public string? ParentCategoryId {get; set;} // null = root, value = subcategory
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}