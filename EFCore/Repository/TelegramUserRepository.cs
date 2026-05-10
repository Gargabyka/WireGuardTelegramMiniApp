using Application.Contracts.Repository;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Repository;

public class TelegramUserRepository : ITelegramUserRepository
{
	private readonly AppDbContext _dbContext;

	public TelegramUserRepository(AppDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public Task<TelegramUser> GetForUpdateAsync(long telegramId, CancellationToken cancellationToken)
		=> _dbContext.TelegramUsers.SingleAsync(x => x.TelegramId == telegramId, cancellationToken);

	public Task<TelegramUser[]> GetUsersAsync(CancellationToken cancellationToken)
		=> _dbContext
			.TelegramUsers
			.AsNoTracking()
			.ToArrayAsync(cancellationToken);

	public Task<TelegramUser?> GetUserByTelegramIdAsync(long telegramId, CancellationToken cancellationToken)
		=> _dbContext
			.TelegramUsers
			.AsNoTracking()
			.FirstOrDefaultAsync(x => x.TelegramId == telegramId, cancellationToken);

	public Task<TelegramUser?> GetUserByTelegramIdForUpdateAsync(long telegramId, CancellationToken cancellationToken)
		=> _dbContext
			.TelegramUsers
			.FirstOrDefaultAsync(x => x.TelegramId == telegramId, cancellationToken);

	public void Add(TelegramUser user)
		=> _dbContext.TelegramUsers.Add(user);

	public void Remove(TelegramUser user)
		=> _dbContext.TelegramUsers.Remove(user);
}