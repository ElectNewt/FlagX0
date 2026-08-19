using FlagX0.Web.Data;
using FlagX0.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
using ROP;

namespace FlagX0.Web.Business.UseCases.Flags
{
	public class BulkUpdateFlagsUseCase(ApplicationDbContext applicationDbContext)
	{
		public async Task<Result<int>> Execute(List<int> flagIds, string operation)
		{
			List<FlagEntity> flags = await applicationDbContext.Flags
				.IgnoreQueryFilters()
				.Where(flag => flagIds.Contains(flag.Id))
				.ToListAsync();

			foreach (FlagEntity flag in flags)
			{
				if (operation == "enable")
				{
					flag.Value = true;
				}
				else if (operation == "disable")
				{
					flag.Value = false;
				}
				else if (operation == "archive")
				{
					flag.IsDeleted = true;
					flag.DeletedtimeUtc = DateTime.Now;
				}

				await applicationDbContext.SaveChangesAsync();
			}

			return flags.Count;
		}
	}
}
