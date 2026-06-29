
using Microsoft.AspNetCore.Mvc;
using OpenSupportAI.Application.CQRS;
using OpenSupportAI.Application.DTOS.Request;

namespace OpenSupportAI.Application.Controllers;

[ApiController]
[Route("[controller]")]
public class KnowledgeBaseController : ControllerBase
{
  private readonly CreateKnowledgeBase _createknowledgbase;
  private readonly SearcKnowledgeBase _searchKnowledgebase;

  public KnowledgeBaseController(CreateKnowledgeBase createKnowledgeBase, SearcKnowledgeBase searcKnowledgeBase)
  {
    _createknowledgbase = createKnowledgeBase;
    _searchKnowledgebase = searcKnowledgeBase;
  }
  [HttpPost]
  public async Task<IActionResult> Create(KnowledgeBaseReq dto)
  {
    var result = await _createknowledgbase.Add(dto);
    return Ok(new
    {
      message = "Question and answer created successfully."
    });
  }
  [HttpGet("search")]
  public async Task<IActionResult> Search([FromQuery] string query)
  {
    if (string.IsNullOrWhiteSpace(query))
      return BadRequest("Query is required.");

    var result = await _searchKnowledgebase.Search(query);

    if (result == null)
      return NotFound(new
      {
        message = "No matching knowledge found."
      });

    return Ok(result);
  }
}