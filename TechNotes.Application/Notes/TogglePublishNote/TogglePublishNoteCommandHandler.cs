
using TechNotes.Application.Users;

namespace TechNotes.Application.Notes.TogglePublishNote;

public class TogglePublishNoteCommandHandler : ICommandHandler<TogglePublishNoteCommand, NoteResponse>
{
    private readonly INoteRepository _noteRepository;
    private readonly IUserService _userService;

    public TogglePublishNoteCommandHandler(INoteRepository noteRepository, IUserService userService)
    {
        this._noteRepository = noteRepository;
        this._userService = userService;
    }

    public async Task<Result<NoteResponse>> Handle(TogglePublishNoteCommand request, CancellationToken cancellationToken)
    {        
        var currentUserCanEdit = await _userService.CurrentUserCanEditNoteAsync(request.NoteId);
        if (!currentUserCanEdit)
        {
            return Result.Fail<NoteResponse>("No tiene permiso para editar esta nota");
        }
        var note = await _noteRepository.GetNoteByIdAsync(request.NoteId);
        if (note is null)
        {
            return Result.Fail<NoteResponse>("Nota no encontrada.");
        }
        note.IsPublished = !note.IsPublished;
        note.UpdatedAt = DateTime.Now;
        if (note.IsPublished)
        {
            note.PublishedAt = DateTime.Now;
        }
        var updateNote = await _noteRepository.UpdateNoteAsync(note);
        if (updateNote is null)
            return Result.Fail<NoteResponse>("No se pudo actualizar la nota.");
        return updateNote.Adapt<NoteResponse>();
    }
}