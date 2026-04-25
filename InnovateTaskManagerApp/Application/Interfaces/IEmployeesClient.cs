using Client.Application.Models;

namespace Client.Application.Interfaces;

public interface IEmployeesClient
{
    Task<PagedResultModel<EmployeeListItemModel>> SearchAsync(EmployeeSearchModel request);

    Task<IReadOnlyCollection<EmployeeLookupModel>> GetLookupAsync();

    Task<EmployeeDetailsModel> GetByIdAsync(int id);

    Task<EmployeeDetailsModel> CreateAsync(SaveEmployeeModel request);

    Task<EmployeeDetailsModel> UpdateAsync(int id, SaveEmployeeModel request);

    Task DeleteAsync(int id);

    Task UploadAvatarAsync(int id, string filePath);

    Task<byte[]?> GetAvatarAsync(int id);
}