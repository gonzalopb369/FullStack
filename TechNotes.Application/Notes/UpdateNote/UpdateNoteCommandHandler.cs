
using TechNotes.Application.Users;

namespace TechNotes.Application.Notes.UpdateNote;

public class UpdateNoteCommandHandler : ICommandHandler<UpdateNoteCommand, NoteResponse?>
{
    private readonly INoteRepository _noteRepository;
    private readonly IUserService _userService;

    public UpdateNoteCommandHandler(INoteRepository noteRepository, IUserService userService)
    {
        this._noteRepository = noteRepository;
        this._userService = userService;
    }
    public async Task<Result<NoteResponse?>> Handle(UpdateNoteCommand request, CancellationToken cancellationToken)
    {
        var noteToUpdate = request.Adapt<Note>();
        var currentUserCanEdit = await _userService.CurrentUserCanEditNoteAsync(noteToUpdate.Id);
        if (!currentUserCanEdit)
        {
            return Result.Fail<NoteResponse?>("No tiene permiso para editar esta nota");
        }
        var updateNote = await _noteRepository.UpdateNoteAsync(noteToUpdate);
        if (updateNote is null)
            return Result.Fail<NoteResponse?>("Nota no encontrada o no se pudo actualizar la nota.");
        return updateNote.Adapt<NoteResponse>();
    }
}
