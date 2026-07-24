using Microsoft.AspNetCore.Mvc;
using TechNotes.Application.Abstractions.RequestHandling;
using TechNotes.Application.Notes;
using TechNotes.Application.Notes.GetNotesByCurrentUser;
using TechNotes.Application.Notes.TogglePublishNote;
using RouteAttribute = Microsoft.AspNetCore.Components.RouteAttribute;


namespace TechNotes.Controllers;

//[Microsoft.AspNetCore.Components.Route("api/[controller]")]
[Route("api/notes")]
[ApiController]
public class NotesController : ControllerBase
{
    private readonly ISender _sender;

    public NotesController(ISender sender)
    {
        this._sender = sender;
    }

    [HttpGet("notes-user")]
    public async Task<ActionResult<List<NoteResponse>>> GetNotesByCurrentUser()
    {        
        var result = await _sender.Send(new GetNotesByCurrentUserQuery());
        if (result.HasFailed)
        {
            return BadRequest(result.ErrorMessage);
        }
        return Ok(result.Value);
    }


    [HttpPatch("{id:int}")]
    public async Task<ActionResult<NoteResponse>> TooglePublishNote(int id)
    {        
        var command = new TogglePublishNoteCommand
        {
            NoteId = id
        };
        var result = await _sender.Send(command);
        if (result.HasFailed)
        {
            return BadRequest(result.ErrorMessage);
        }
        return Ok(result.Value);
    }
}