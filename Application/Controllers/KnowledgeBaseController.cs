
using Microsoft.AspNetCore.Mvc;
using OpenSupportAI.Application.CQRS;
using OpenSupportAI.Application.CQRS.Command;
using OpenSupportAI.Application.CQRS.Query;
using OpenSupportAI.Application.DTOS;

namespace OpenSupportAI.Application.Controllers;

[ApiController]
[Route("/knowledge")]
public class KnowledgeBaseController : ControllerBase
{
  private readonly KnowledeBaseCommand _knowledgeBaseCommand;
  private readonly KnowledgeBaseQuery _knowledgeBaseQuery;

  public KnowledgeBaseController(KnowledeBaseCommand knowledeBaseCommand, KnowledgeBaseQuery knowledgeBaseQuery)
  {
    _knowledgeBaseCommand = knowledeBaseCommand;
    _knowledgeBaseQuery = knowledgeBaseQuery;
  }
  [HttpPost]
  public async Task<IActionResult> Create(CreateKnowledgeBaseDTO dto)
  {
    try
    {
      var result = await _knowledgeBaseCommand.Add(dto);

      return Ok(new
      {
        message = "Knowledgebase created successfully."
      });
    }
    catch (Exception ex)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new
      {
        message = "An error occurred while creating the knowledge base entry.",
        error = ex.Message
      });
    }
  }
  [HttpGet]
  public async Task<ActionResult<ResponseKnowledgeBaseDTO[]>> Get([FromQuery] int id)
  {
    try
    {
      var result = await _knowledgeBaseQuery.Get(id);
      return Ok(result);
    }
    catch (Exception ex)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new
      {
        message = "An error occurred while retriving the knowledge base entry.",
        error = ex.Message
      });
    }
  }
  [HttpGet("get_all")]
  public async Task<ActionResult<ResponseKnowledgeBaseDTO[]>> GetAll()
  {
    return await _knowledgeBaseQuery.GetAll();
  }
  [HttpDelete]
  public async Task<IActionResult> Delete([FromQuery] int Id)
  {
    try
    {
      var result = await _knowledgeBaseCommand.Delete(Id);
      return Ok(new
      {
        message = "Record deleted successfully"
      });
    }
    catch (Exception ex)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new
      {
        message = "An error occurred while deleting the knowledge base entry.",
        error = ex.Message
      });
    }
  }
  [HttpGet("search_embeddings")]
  public async Task<ActionResult<ResponseKnowledgeBaseDTO>> Search([FromQuery] string query)
  {
    if (string.IsNullOrWhiteSpace(query))
      return BadRequest("Query is required.");

    var result = await _knowledgeBaseQuery.Search(query);

    if (result == null)
      return NotFound(new
      {
        message = "No matching knowledge found."
      });

    return Ok(result);
  }

  [HttpPatch]
  public async Task<ActionResult<ResponseKnowledgeBaseDTO>> Update(UpdateKnowledgeBaseDto dto)
  {
    try
    {
      var result = await _knowledgeBaseCommand.Update(dto);
      return Ok(result);
    }
    catch (Exception ex)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new
      {
        message = "An error occurred while updating the knowledge base entry.",
        error = ex.Message
      });
    }
  }
}