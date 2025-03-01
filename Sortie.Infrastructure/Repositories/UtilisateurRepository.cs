using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Enums;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Infrastructure.Repositories
{
    public class UtilisateurRepository : RepositoryBase<UtilisateurDto>, IUtilisateurRepository
    {
        private readonly IMapper _mapper;

        public UtilisateurRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<UtilisateurDto>> GetAllAsync()
        {
            var UtilisateurList = await _dbContext.Utilisateurs
                .Include(u => u.Participations)
                .Include(u => u.Commentaires)
                .Include(u => u.NoterSorties)
                .Include(u => u.SignalementSorties)
                .Include(u => u.SignalementCommentaires)
                .Include(u => u.SortieFavorites)
                .ToListAsync();

            var UtilisateurEntityList = _mapper.Map<List<UtilisateurDto>>(UtilisateurList);

            return UtilisateurEntityList;
        }

        public async Task<UtilisateurDto> GetById(int id)
        {
            var Utilisateur = await _dbContext.Utilisateurs.FirstOrDefaultAsync(x => x.Id == id);
            return _mapper.Map<UtilisateurDto>(Utilisateur);
        }

        public async Task<UtilisateurDto> GetByEmail(string email)
        {
            var Utilisateur = await _dbContext.Utilisateurs.FirstOrDefaultAsync(x => x.Email == email);
            return _mapper.Map<UtilisateurDto>(Utilisateur);
        }

        public async Task<bool> UpdateAsync(UtilisateurDto utililisateurDto)
        {
            var utilisateurExistante = await _dbContext.Utilisateurs
                .Include(u => u.Participations)
                .Include(u => u.Commentaires)
                .Include(u => u.NoterSorties)
                .Include(u => u.SignalementSorties)
                .Include(u => u.SignalementCommentaires)
                .Include(u => u.SortieFavorites)
                .FirstOrDefaultAsync(u => u.Id == utililisateurDto.Id);

            if (utilisateurExistante == null)
                return false;

            //Met à jour uniquement les champs
            utilisateurExistante.Nom = utililisateurDto.Nom;
            utilisateurExistante.Prenom = utililisateurDto.Prenom;
            utilisateurExistante.Latitude = utililisateurDto.Latitude;
            utilisateurExistante.Longitude = utililisateurDto.Longitude;
            utilisateurExistante.GooglePlaceId = utililisateurDto.GooglePlaceId;
            utilisateurExistante.DateDeNaissance = utililisateurDto.DateDeNaissance;
            utilisateurExistante.ImageUrl = utililisateurDto.ImageUrl;
            utilisateurExistante.Genre = utililisateurDto.Genre;
            utilisateurExistante.StatutUtilisateur = utililisateurDto.StatutUtilisateur;

            _mapper.Map(utililisateurDto, utilisateurExistante);

            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<UtilisateurDto?> ChangerStatutAsync(int Id, StatutUtilisateurEnum nouveauStatut)
        {
            var utilisateur = await _dbContext.Utilisateurs.FindAsync(Id);
            if (utilisateur == null)
                return null;

            utilisateur.StatutUtilisateur = nouveauStatut.ToString(); // Mise à jour du statut
            await _dbContext.SaveChangesAsync(); // Sauvegarde en base

            return _mapper.Map<UtilisateurDto>(utilisateur); // Retourne l'utilisateur modifiée
        }


        //public async Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login)
        //{
        //    //var Utilisateur = await _dbContext.Utilisateurs
        //    //    //.Include(u => u.IdRoleNavigation)
        //    //    //.Include(u => u.IdDepartementNavigation)
        //    //    .FirstOrDefaultAsync(u => u.Email == login.Email && u.Password == login.Password);

        //    //return _mapper.Map<UtilisateurDto>(Utilisateur);
        //}

    }
}
