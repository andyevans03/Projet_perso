﻿using Microsoft.AspNetCore.Mvc;
using Sortie.Domain.Entities;
using Sortie.Domain.Enums;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Application.Dtos;
using Google.Apis.Auth;

namespace Sortie.Application
{
    public interface IUtilisateurService
    {
        Task<IEnumerable<UtilisateurDto>> GetAll();

        Task<UtilisateurDto> GetById(int id);

        Task<bool> ArchiverUtilisateur(int id);
        Task<UtilisateurDto> GetByEmail(string email);


        Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login); 

        Task<List<SortieDto>> GetSortiesUtilisateur(int utilisateurId);

        Task<bool> UpdateUtilisateur(int id, UpdateUtilisateurDto updateDto);

        Task<UtilisateurDto> ChangeMail(int id, string email);
        //Task<UtilisateurDto> BlockUser(int id); 

        Task<bool> AddUser(CreationUtilisateurDto utilisateurdto);

        Task<UtilisateurDto> ChangePassword(int id, string oldpassword, string newpassword);
        //Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login);

        Task<IList<UtilisateurDto>> GetModeratorsBySearch(string? search);

        Task<UtilisateurDto> BloquerUtilisateur(int id);


        Task<UtilisateurDto> DebloquerUtilisateur(int id);

        Task<IEnumerable<UtilisateurDto>> GetModerators();

        Task<UtilisateurDto?> GetModeratorById(int id);

        Task<UtilisateurDto> GetByEmailAsync(string email);

        Task<UtilisateurDto> CreateFromGoogleAsync(GoogleJsonWebSignature.Payload payload);


        Task<bool> UpdateModerator(int id, UtilisateurDto updatedModerator);

        Task<bool> DeleteModerator(int id);

        Task<IList<UtilisateurDto>> FilterModeratorsByDate(DateTime dateEmbaucheMin, DateTime dateEmbaucheMax);

        Task<bool> RestaurerUtilisateurAsync(int id);
        Task<IEnumerable<UtilisateurDto>> GetUtilisateursParDate(DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<UtilisateurDto>> GetUsersByName(string nom);


        Task<IEnumerable<UtilisateurDto>> GetTop10RecentUsers();






    }

}
