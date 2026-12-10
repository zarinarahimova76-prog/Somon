using Asp.Versioning;
using Application.DTOs.Categories;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<CategoryResponseDto>>>> GetAll()
    {
        var categories = await _service.GetAllAsync();

        return Ok(new ApiResponse<List<CategoryResponseDto>>
        {
            StatusCode = 200,
            Message = "Категории получены",
            Data = categories
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<CategoryResponseDto>>> GetById(int id)
    {
        var category = await _service.GetByIdAsync(id);
        if (category == null)
        {
            return NotFound(new ApiResponse<CategoryResponseDto>
            {
                StatusCode = 404,
                Message = "Категория не найдена"
            });
        }

        return Ok(new ApiResponse<CategoryResponseDto>
        {
            StatusCode = 200,
            Message = "Категория найдена",
            Data = category
        });
    }

    [HttpGet("{id:int}/subcategories")]
    public async Task<ActionResult<ApiResponse<List<CategoryResponseDto>>>> GetSubcategories(int id)
    {
        var categories = await _service.GetSubcategoriesAsync(id);
        if (categories == null)
        {
            return NotFound(new ApiResponse<List<CategoryResponseDto>>
            {
                StatusCode = 404,
                Message = "Родительская категория не найдена"
            });
        }

        return Ok(new ApiResponse<List<CategoryResponseDto>>
        {
            StatusCode = 200,
            Message = "Подкатегории получены",
            Data = categories
        });
    }
}
