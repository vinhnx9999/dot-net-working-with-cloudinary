var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.VinhManageFiles_APIs>("vinhmanagefiles-apis");

builder.Build().Run();
