using apbd_tut_8_s33636.DTOs;
using apbd_tut_8_s33636.Entities;
using apbd_tut_8_s33636.Exceptions;
using apbd_tut_8_s33636.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd_tut_8_s33636.Controllers;


[ApiController]
[Route("/api/pcs/")]
public class PCController : ControllerBase
{
    public PCController(IDbService dbService)
    {
        _dbService = dbService;
    }
    
    private readonly IDbService _dbService;
    
    [HttpGet]
    public async Task<IActionResult> GetPcs()
    {
        try
        {
            return Ok(await _dbService.GetPCs());
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    [HttpGet]
    [Route("{id}/components")]
    public async Task<IActionResult> GetPCInfo([FromRoute] int id)
    {
        try
        {
            return Ok( await _dbService.GetPC(id));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> PostPC([FromBody] CreatePCDto dto)
    {
        try
        {
            PCResponseDto pc = await _dbService.addPC(dto);
            return Created($"/api/pcs/{pc.Id}", pc);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    [HttpPut]
    [Route("{id}")]
    public async Task<IActionResult> PutPC([FromRoute] int id, [FromBody] EditPCDto dto)
    {
        try
        {
            PCResponseDto pc = await _dbService.editPC(id, dto);
            return Ok(pc);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    [HttpDelete]
    [Route("{id}")]
    public async Task<IActionResult> DeletePC([FromRoute] int id)
    {
        try
        {
            await _dbService.deletePC(id);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
        
        
    }
    
}