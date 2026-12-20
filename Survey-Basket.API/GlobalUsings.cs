global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
global using Microsoft.Extensions.Options;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Identity;

global using Mapster;
global using FluentValidation;

global using Survey_Basket.API.Entities;
global using Survey_Basket.API.Services;
global using Survey_Basket.API.Contracts.Polls;
global using Survey_Basket.API.Persistence;
global using Survey_Basket.API.Contracts.Authentication;
global using Survey_Basket.API.Authentication;
global using Survey_Basket.API.Abstractions;
global using Survey_Basket.API.Errors;
global using Survey_Basket.API.Extensions;
global using Survey_Basket.API.Contracts.Results;
global using Survey_Basket.API.Abstractions.Consts;
global using Survey_Basket.API.Authentication.Filters;
