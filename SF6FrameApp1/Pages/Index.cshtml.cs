using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SF6FrameApp1.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SF6FrameApp1.Pages
{
    public class IndexModel : PageModel
    {
        public List<string> Characters { get; set; } = new List<string>();
        public List<string> Moves { get; set; } = new List<string>();

        [BindProperty(SupportsGet = true)]
        public string SelectedCharacterName { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string SelectedMoveName { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string SelectedOpponentName { get; set; } = string.Empty;

        public string HitResult { get; set; } = string.Empty;
        public string BlockResult { get; set; } = string.Empty;
        public string PunishMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            if (MoveDataRepository.AllMoves != null)
            {
                Characters = MoveDataRepository.AllMoves
                    .Select(m => m.CharacterName)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();
            }
        }

        public void OnPostLoadMoves()
        {
            OnGet();
            if (!string.IsNullOrEmpty(SelectedCharacterName) && MoveDataRepository.AllMoves != null)
            {
                Moves = MoveDataRepository.AllMoves
                    .Where(m => m.CharacterName == SelectedCharacterName)
                    .Select(m => m.MoveName)
                    .OrderBy(m => m)
                    .ToList();
            }
        }

        public void OnPostCalculate()
        {
            OnPostLoadMoves();
            if (!string.IsNullOrEmpty(SelectedCharacterName) && !string.IsNullOrEmpty(SelectedMoveName) && MoveDataRepository.AllMoves != null)
            {
                var moveData = MoveDataRepository.AllMoves.FirstOrDefault(
                    m => m.CharacterName == SelectedCharacterName && m.MoveName == SelectedMoveName
                );

                if (moveData != null)
                {
                    if (int.TryParse(moveData.HitAdvantage, out int hitFrames))
                    {
                        HitResult = $"{Math.Abs(hitFrames)}F {(hitFrames >= 0 ? "有利" : "不利")}";
                    }
                    else
                    {
                        HitResult = moveData.HitAdvantage ?? "データなし";
                    }

                    if (int.TryParse(moveData.BlockAdvantage, out int blockFrames))
                    {
                        BlockResult = $"{Math.Abs(blockFrames)}F {(blockFrames >= 0 ? "有利" : "不利")}";

                        if (blockFrames < 0)
                        {
                            var allMovesOfOpponent = MoveDataRepository.AllMoves
                                .Where(m => m.CharacterName == SelectedOpponentName)
                                .ToList();

                            var punishMoves = allMovesOfOpponent
                                .Where(m => m.Startup.HasValue && m.Startup.Value > 0 && m.Startup.Value <= Math.Abs(blockFrames))
                                .ToList();

                            if (punishMoves.Any())
                            {
                                PunishMessage = "確定反撃があります！";
                                foreach (var punishMove in punishMoves)
                                {
                                    PunishMessage += $" {punishMove.CharacterName}の{punishMove.MoveName} ({punishMove.Startup}F)で確定反撃！";
                                }
                            }
                            else
                            {
                                PunishMessage = "確定反撃はありません。";
                            }
                        }
                    }
                    else
                    {
                        BlockResult = moveData.BlockAdvantage ?? "データなし";
                        PunishMessage = "確定反撃の判定はできません。";
                    }
                }
                else
                {
                    HitResult = "技が見つかりません。";
                    BlockResult = "技が見つかりません。";
                }
            }
        }
    }
}