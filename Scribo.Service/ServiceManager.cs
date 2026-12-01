using AutoMapper;
using Scribo.Core.Interfaces;

namespace Scribo.Service
{
    public class ServiceManager(IRepositoryManager repositoryManager,IMapper mapper, 
        /*IAudioTranscriptionService transcriptionService,*/ /*ITextSummarizationService summarizationService,*/
        IFileStorageService fileStorage,ILectureQueue queueService) : IServiceManager
    {
        private readonly Lazy<ILectureService> _lectureService = new(() => new LectureService(repositoryManager,mapper
            /*transcriptionService, summarizationService*/,fileStorage, queueService));
        public ILectureService LectureService => _lectureService.Value;
    }
}
