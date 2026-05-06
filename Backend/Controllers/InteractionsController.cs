using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskForge.API.Data;
using TaskForge.Backend.DTOs.Interactions;
using TaskForge.Backend.Models;

namespace TaskForge.Backend.Controllers
{
    [ApiController]
    [Route("api/interactions")]
    [Authorize]
    public class InteractionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InteractionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================================================
        // 1️⃣ CREATE INTERACTION (Customer → Contractor)
        // ==================================================
        [HttpPost]
        public async Task<IActionResult> CreateInteraction(CreateInteractionDto dto)
        {
            var interaction = new Interaction
            {
                ContractorId = dto.ContractorId,
                CustomerId = dto.CustomerId,
                InteractionType = dto.InteractionType,
                Status = dto.Status,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            interaction.LeadScore = CalculateLeadScore(interaction);
            interaction.IsHighQuality = interaction.LeadScore >= 70;

            _context.Interactions.Add(interaction);
            await _context.SaveChangesAsync();

            await LogAdminAction(
                "Create Interaction",
                "Interaction",
                interaction.InteractionId,
                $"LeadScore: {interaction.LeadScore}"
            );

            return Ok(new
            {
                message = "Interaction recorded",
                interaction.InteractionId,
                interaction.LeadScore,
                interaction.IsHighQuality
            });
        }

        // ==================================================
        // 2️⃣ ADMIN – VIEW ALL INTERACTIONS
        // ==================================================
        [HttpGet]
        public async Task<IActionResult> GetAllInteractions()
        {
            if (!IsAdmin())
                return Forbid();

            var interactions = await _context.Interactions
                .Include(i => i.Contractor)
                .Include(i => i.Customer)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            return Ok(interactions);
        }

        // ==================================================
        // 3️⃣ ADMIN – UPDATE INTERACTION STATUS
        // ==================================================
        [HttpPut("{interactionId}/status")]
        public async Task<IActionResult> UpdateStatus(
            int interactionId,
            string status,
            string notes)
        {
            if (!IsAdmin())
                return Forbid();

            var interaction = await _context.Interactions.FindAsync(interactionId);
            if (interaction == null)
                return NotFound();

            interaction.Status = status;
            interaction.Notes = notes;
            interaction.LeadScore = CalculateLeadScore(interaction);
            interaction.IsHighQuality = interaction.LeadScore >= 70;

            await _context.SaveChangesAsync();

            await LogAdminAction(
                "Update Interaction Status",
                "Interaction",
                interactionId,
                $"Status: {status}"
            );

            return Ok(new { message = "Interaction updated" });
        }

        // ==================================================
        // 4️⃣ FOLLOW-UP (Email / WhatsApp – Logged Only)
        // ==================================================
        [HttpPost("{interactionId}/follow-up")]
        public async Task<IActionResult> SendFollowUp(
            int interactionId,
            string channel,
            string message)
        {
            if (!IsAdmin())
                return Forbid();

            var interaction = await _context.Interactions.FindAsync(interactionId);
            if (interaction == null)
                return NotFound();

            var followUp = new FollowUpLog
            {
                InteractionId = interactionId,
                Channel = channel,
                Message = message,
                SentAt = DateTime.UtcNow,
                SentBy = GetActor()
            };

            _context.FollowUpLogs.Add(followUp);

            await LogAdminAction(
                "Send Follow-Up",
                "Interaction",
                interactionId,
                $"Channel: {channel}"
            );

            await _context.SaveChangesAsync();

            return Ok(new { message = "Follow-up logged" });
        }

        // ==================================================
        // 5️⃣ CONTRACTOR PERFORMANCE (ADMIN VIEW)
        // ==================================================
        [HttpGet("performance")]
        public async Task<IActionResult> ContractorPerformance()
        {
            if (!IsAdmin())
                return Forbid();

            var performance = await _context.Contractors
                .Include(c => c.Portfolios)
                .Include(c => c.Interactions)
                .Select(c => new
                {
                    c.ContractorId,
                    c.BusinessName,
                    TotalLeads = c.Interactions.Count,
                    Converted = c.Interactions.Count(i => i.Status == "Converted"),
                    AvgLeadScore = c.Interactions.Any()
                        ? Math.Round(c.Interactions.Average(i => i.LeadScore), 2)
                        : 0,
                    VerifiedPortfolios = c.Portfolios.Count(p => p.IsVerified)
                })
                .OrderByDescending(x => x.AvgLeadScore)
                .ToListAsync();

            return Ok(performance);
        }

        // ==================================================
        // 🧠 LEAD SCORING ENGINE
        // ==================================================
        private int CalculateLeadScore(Interaction interaction)
        {
            int score = 0;

            if (interaction.InteractionType == "Quote")
                score += 40;

            if (interaction.Status == "Contacted")
                score += 30;

            if (interaction.Status == "Converted")
                score += 30;

            if (interaction.Status == "Lost")
                score -= 20;

            return Math.Clamp(score, 0, 100);
        }

        // ==================================================
        // 🗃️ ADMIN AUDIT LOG
        // ==================================================
        private async Task LogAdminAction(
            string action,
            string entity,
            int? entityId,
            string details)
        {
            var log = new AdminAuditLog
            {
                Action = action,
                Entity = entity,
                EntityId = entityId,
                Details = details,
                PerformedBy = GetActor(),
                PerformedAt = DateTime.UtcNow
            };

            _context.AdminAuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        // ==================================================
        // HELPERS (NO ROLES REQUIRED)
        // ==================================================
        private bool IsAdmin()
        {
            // TEMP: any authenticated admin endpoint access
            // Later: JWT claim or AdminUser table check
            return true;
        }

        private string GetActor()
        {
            return User.FindFirstValue(ClaimTypes.Name)
                ?? User.FindFirstValue(ClaimTypes.Email)
                ?? "System";
        }
    }
}
