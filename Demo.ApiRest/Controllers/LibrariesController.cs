using System.Net;
using Demo.ApiRest.Mappers;
using Demo.DTO;
using Demo.Service;
using Microsoft.AspNetCore.Mvc;
using Shared;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Demo.ApiRest.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LibrariesController : ControllerBase
{
    private readonly ILibraryService _libraryService;

    public LibrariesController(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }
    
    // GET: api/<LibrariesController>?index=0&count=10
    [HttpGet]
    public IActionResult GetAll([FromQuery] PageRequest pageRequest)
    {
        var pageResponse = _libraryService.GetAll(pageRequest).ToDto();

        if (!pageResponse.Results.Any())
        {
            NoContent();
        }

        return Ok(pageResponse);
    }

    // GET api/<LibrariesController>/5
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        try
        {
            return Ok(_libraryService.GetOne(id).ToDto());
        }
        catch (InvalidOperationException ex)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            return StatusCode((int)HttpStatusCode.InternalServerError);
        }
    }

    // POST api/<LibrariesController>
    [HttpPost]
    public IActionResult Post(LibraryDto library)
    {
        var entityToAdd = library.ToEntity(); 
        var entityAdded = _libraryService.Add(entityToAdd).ToDto();
        //return entityAdded;
        //return Created(); 
        return CreatedAtAction(nameof(Get), new { Id = entityAdded.Id}, entityAdded);
    }

    // PUT api/<LibrariesController>/5
    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] LibraryDto library)
    {
        library.Id = id;
        var libToUpdate = library.ToEntity();
        return Ok(_libraryService.Update(libToUpdate).ToDto());
    }

    // DELETE api/<LibrariesController>/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _libraryService.Delete(id);
        return Ok();
    }
}
