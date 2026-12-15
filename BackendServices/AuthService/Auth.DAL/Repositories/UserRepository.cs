using Auth.DAL.ApplicationDbContext;
using Auth.DAL.Entities;
using Auth.DAL.RepositoriesContracts;
using Microsoft.EntityFrameworkCore;

namespace Auth.DAL.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDBContext _dbContext;

    public UserRepository(ApplicationDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> GetUserByEmailAsync(string email) // GetUserByEmailAsync method to retrieve a user by their email from the database
    {
        return await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetUserByIdAsync(Guid userId) // GetUserByIdAsync method to retrieve a user by their ID from the database
    {
        return await _dbContext.Users
            .FirstOrDefaultAsync(u => u.UserId == userId);
    }

    public async Task<User> AddUserAsync(User user) // AddUserAsync method to add a new user to the database
    {
        await _dbContext.Users.AddAsync(user);
        await _dbContext.SaveChangesAsync();

        return user;
    } 

    public async Task<User> UpdateUserAsync(User user) // UpdateUserAsync method to update an existing user in the database
    {
        _dbContext.Users.Update(user);
        await _dbContext.SaveChangesAsync();

        return user;
    } 
}