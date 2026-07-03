
using Microsoft.AspNetCore.Mvc;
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
    var result = await _knowledgeBaseCommand.Add(dto);

    return Ok(new
    {
      message = "Knowledgebase created successfully.",
      data = result
    });
  }
  [HttpGet("{id:int}")]
  public async Task<ActionResult<ResponseKnowledgeBaseDTO[]>> Get(int id)
  {
    var result = await _knowledgeBaseQuery.Get(id);
    return Ok(result);
  }
  [HttpGet]
  public async Task<ActionResult<ResponseKnowledgeBaseDTO[]>> GetAll()
  {
    return await _knowledgeBaseQuery.GetAll();
  }
  [HttpDelete("{id:int}")]
  public async Task<IActionResult> Delete(int id)
  {
    var result = await _knowledgeBaseCommand.Delete(id);
    return Ok(new
    {
      message = "Record deleted successfully"
    });

  }
  [HttpGet("search")]
  public async Task<ActionResult<ResponseKnowledgeBaseDTO>> Search([FromQuery] string query)
  {
    var result = await _knowledgeBaseQuery.Search(query);
    return Ok(result);
  }

  [HttpPatch]
  public async Task<ActionResult<ResponseKnowledgeBaseDTO>> Update(UpdateKnowledgeBaseDto dto)
  {
    var result = await _knowledgeBaseCommand.Update(dto);
    return Ok(result);
  }
}