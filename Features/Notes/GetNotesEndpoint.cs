using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

public static class GetNotesEndpoint
{
    public static void MapGetNotesEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/notes", async (AppDbContext db, ClaimsPrincipal user) =>
        {
            var userClaimId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userClaimId, out var userId))
            {
                return Results.Unauthorized();
            }

            var notes = await db.Notes.Where(n => n.UserId == userId)
                                    .OrderByDescending(n => n.IsPinned)
                                    .ThenByDescending(n => n.CreatedAt)
                                    .Select(n => new GetNotesResponse(n.Id,
                                                                    n.Title,
                                                                    n.Content,
                                                                    n.IsPinned,
                                                                    n.CreatedAt,
                                                                    n.UpdatedAt
                                                                    )).ToListAsync();
                                                                
            return Results.Ok(notes);


        }).RequireAuthorization();
    }
    public record GetNotesResponse(
        Guid Id,
        string Title,
        string Content,
        bool IsPinned,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
    
}