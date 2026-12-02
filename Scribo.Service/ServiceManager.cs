using AutoMapper;
using Scribo.Core.Interfaces;

namespace Scribo.Service
{
    public class ServiceManager(IRepositoryManager repositoryManager,IMapper mapper, 
        
        IFileStorageService fileStorage,ILectureQueue queueService) : IServiceManager
    {
        private readonly Lazy<ILectureService> _lectureService = new(() => new LectureService(repositoryManager, mapper, fileStorage, queueService));
        public ILectureService LectureService => _lectureService.Value;
    }
}
