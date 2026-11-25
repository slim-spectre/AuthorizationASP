using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

public static class GetNoteByIdEndpoint
{
    public static void MapGetNoteByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/notes/{id:guid}", async (Guid id,AppDbContext db, ClaimsPrincipal user) =>
        {
            var userClaimId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userClaimId, out var userId))
            {
                return Results.Unauthorized();
            }

            var note = await db.Notes.Where(n => n.UserId == userId && n.Id == id)
                                    .Select(n => new GetNoteResponse(n.Id,
                                                                    n.Title,
                                                                    n.Content,
                                                                    n.IsPinned,
                                                                    n.CreatedAt,
                                                                    n.UpdatedAt
                                                                    )).FirstOrDefaultAsync();
            if(note is null)
            {
                return Results.Problem(
                    detail: $"Note with Id:{id} does not exist",
                    statusCode: StatusCodes.Status404NotFound
                );
            }                                               
            return Results.Ok(note);
        }).RequireAuthorization();
    }
    public record GetNoteResponse(
        Guid Id,
        string Title,
        string Content,
        bool IsPinned,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
    
}