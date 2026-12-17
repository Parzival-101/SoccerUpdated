using SoccerUpdated.Models;

namespace SoccerUpdated.Dto
{
    public static class PlayerMappings
    {
        public static PlayerDto ToDto(this Players player)
        {
            return new PlayerDto
            {
                Id = player.Id,
                Name = player.Name,
                BirthDate = player.BirthDate,
                Club = player.Club == null ? null : new ClubDto { Id = player.Club.Id, Name = player.Club.Name },
                ClubId = player.ClubId,
                Position = player.Position,
                Country = player.Country
            };
        }

        public static Players ToModel(this PlayerDto dto)
        {
            var player = new Players();
            dto.CopyTo(player);
            return player;
        }

        public static void CopyTo(this PlayerDto dto, Players player)
        {
            player.Id = dto.Id;
            player.Name = dto.Name;
            player.BirthDate = dto.BirthDate;
            player.ClubId = dto.ClubId;
            player.Position = dto.Position;
            player.Country = dto.Country;

            if (dto.Club == null)
            {
                player.Club = null;
                return;
            }

            // Update a loaded club in place so Entity Framework keeps tracking it.
            if (player.Club == null)
                player.Club = new Club();

            player.Club.Id = dto.Club.Id;
            player.Club.Name = dto.Club.Name;
        }
    }
}
