using CodeFirst.DTOs;
using CodeFirst.Exceptions;
using CodeFirst.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirst.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PCsController : ControllerBase
{
    private readonly IDbService _dbService;

    public PCsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetPCs()
    {
        try
        {
            var res = await _dbService.GetAllPcs();
            return Ok(res);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [Route("{id}/components")]
    [HttpGet]
    public async Task<IActionResult> GetPCsComponentsById(int id)
    {
        try
        {
            var res = await _dbService.GetPCsComponentsById(id);
            return Ok(res);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [HttpPost]
    public async Task<IActionResult> AddPc(AddPcDto addPcDto)
    {
        var newPc = await _dbService.AddPcAsync(addPcDto);
        return Created($"api/pcs/{newPc.Id}", newPc);
    }
    
    [Route("{id}")]
    [HttpPut]
    public async Task<IActionResult> UpdatePc(int id, UpdatePcDto updatePcDto)
    {
        try
        {
            await _dbService.UpdatePcAsync(id, updatePcDto);
            return NoContent();   
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        } 
    }

    [Route("{id}")]
    [HttpDelete]
    public async Task<IActionResult> RemovePcs(int id)
    {
        try
        {
            await _dbService.RemovePcByIdAsync(id);
            return NoContent();   
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
}