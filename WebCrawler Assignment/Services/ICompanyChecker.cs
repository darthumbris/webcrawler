using WebCrawler.Models;

namespace WebCrawler.Services;

public interface ICompanyChecker
{
    Task<CompanyCheckResult> CheckCompanyAsync(Uri domainUrl, SessionEntry session, CancellationToken cancellationToken);
}
