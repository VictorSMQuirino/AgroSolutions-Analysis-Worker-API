using AgroSolutions_AnalysisWorker.Domain.Entities;
using AgroSolutions_AnalysisWorker.Domain.Interfaces.Repositories;
using AgroSolutions_AnalysisWorker.Infrastructure.Data;

namespace AgroSolutions_AnalysisWorker.Infrastructure.Repositories;

public class SensorReadingRepository(AgroSolutionsAnalysisWorkerDbContext context)
    : BaseRepository<SensorReading>(context), ISensorReadingRepository;