using Application.Features.Categories.Commands.CreateCategory;
using Application.Features.Categories.Commands.UpdateCategory;
using Application.Features.Categories.Queries.GetCategoriesList;
using Application.Features.Categories.Queries.GetCategoryDetail;
using Domain.Common.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController(IMediator mediator) : Controller
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{id}", Name = "GetCategoryDetails")]
    [ProducesResponseType(typeof(GetCategoryDetailQueryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategoryDetails(Guid id)
    {
        var getCategoryDetailQuery = new GetCategoryDetailQuery { Id = id };
        var response = await _mediator.Send(getCategoryDetailQuery);
        return Ok(response);
    }
    
    [HttpGet("", Name = "GetAllCategories")]
    [ProducesResponseType(typeof(GetCategoriesListQueryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCategories()
    {
        var response = await _mediator.Send(new GetCategoriesListQuery());
        return Ok(response);
    }

    [HttpPost("", Name = "CreateCategory")]
    [ProducesResponseType(typeof(CreateCategoryCommandResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryCommand createCategoryCommand)
    {
        var response = await _mediator.Send(createCategoryCommand);
        return CreatedAtAction(nameof(GetCategoryDetails), new { id = response.Data.Id }, response);
    }

    [HttpPut("{id}", Name = "UpdateCategory")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] UpdateCategoryDto updateCategoryDto)
    {
        var command = new UpdateCategoryCommand() {Id = id, Name = updateCategoryDto.Name, Type = updateCategoryDto.Type};
        await _mediator.Send(command);
        return NoContent();
    }
}
