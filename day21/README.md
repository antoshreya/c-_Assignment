

A healthcare group needs a report-generation service that experiences high demand at the end of every month and remains mostly idle during the rest of the month.

The organization requires a scalable, secure, and cost-effective cloud solution to generate reports, store healthcare data, and monitor application performance.

---

# Task 1: Compare Virtual Machine and Container-Based Deployment

## Virtual Machine Deployment

A Virtual Machine (VM) is a software-based computer that runs its own operating system on physical hardware using a hypervisor.

### Advantages
- Provides isolation between applications.
- Supports different operating systems.
- Offers control over the operating system and environment.

### Disadvantages
- Requires more computing resources.
- Takes longer to start compared with containers.
- Maintaining multiple VMs increases management effort.
- Resources may remain unused during idle periods.

## Container-Based Deployment

Containers package an application and its dependencies into a single deployable unit. They share the host operating system kernel and run in isolated environments.

### Advantages
- Lightweight compared with virtual machines.
- Faster startup.
- Easy to deploy across compatible environments.
- Supports rapid scaling.
- Uses resources efficiently.

### Disadvantages
- Requires container management and orchestration.
- Security configuration is important.
- Persistent data requires appropriate storage management.

## Comparison Table

| Feature | Virtual Machine | Container |
|---|---|---|
| Operating system | Separate guest OS | Shares host kernel |
| Resource usage | Higher | Generally lower |
| Startup time | Slower | Faster |
| Scalability | Requires VM provisioning | Supports rapid scaling |
| Portability | Depends on VM configuration | Highly portable |
| Maintenance | OS-level maintenance | Host and image maintenance |
| Cost | Can be expensive when idle | Can reduce idle compute costs |

## Recommendation: Container-Based Deployment

Container-based deployment is recommended for the healthcare report-generation service.

### Reasons

1. The service experiences high demand mainly at month-end.
2. Containers can scale out when report requests increase.
3. Containers can scale in when demand decreases.
4. Containers use fewer resources compared with running separate operating systems for every application instance.
5. Docker makes application deployment consistent across environments.
6. Container orchestration helps automate scaling and deployment.

**Recommended AWS service:** Amazon ECS with AWS Fargate.

AWS Fargate runs containers without requiring the organization to manage the underlying EC2 servers.

---

# Task 2: Design the AWS Cloud Architecture

## AWS Architecture Diagram

```text
                  HEALTHCARE USERS
                         |
                         v
              Application Load Balancer
                         |
                         v
               Amazon ECS with Fargate
                         |
                  C# Report Service
                         |
              +----------+----------+
              |                     |
              v                     v
       SQL Server 2025         Amazon S3
       Database               Object Storage
              |
              v
       Report Metadata

       Amazon CloudWatch
       - Application Logs
       - CPU and Memory Metrics
       - Error Monitoring
       - Performance Monitoring

       ECS Auto Scaling
       - Scale Out during month-end
       - Scale In during normal days
```

## Architecture Components

| Component | AWS Service | Purpose |
|---|---|---|
| Application entry | Application Load Balancer | Receives and distributes report requests |
| Compute | Amazon ECS with AWS Fargate | Runs C# report-generation containers |
| Auto-scaling | ECS Service Auto Scaling | Adjusts container count based on demand |
| Database | SQL Server 2025 on a supported AWS hosting platform | Stores healthcare records and report metadata |
| Object storage | Amazon S3 | Stores generated report files |
| Monitoring | Amazon CloudWatch | Monitors application performance and logs |
| Security | AWS IAM and VPC | Controls access and isolates resources |

## Working of the Architecture

1. Healthcare users submit report-generation requests.
2. The Application Load Balancer receives the requests.
3. Requests are distributed to C# application containers running in ECS Fargate.
4. The C# service retrieves the required healthcare information from SQL Server 2025.
5. The service generates the requested reports.
6. Generated report files are stored in Amazon S3.
7. Report metadata and file references are stored in SQL Server.
8. CloudWatch monitors CPU usage, memory, application logs, and errors.
9. ECS Auto Scaling increases the number of containers during month-end demand and decreases them when the workload becomes low.

## Security Considerations

- Run application containers and the database in private subnets.
- Allow public access only through the Application Load Balancer.
- Use IAM roles to control access to S3.
- Encrypt database records and report files at rest.
- Use secure connections for data transmission.
- Store passwords and secrets using AWS Secrets Manager.
- Enable monitoring and auditing.

**Note:** Confirm SQL Server 2025 support in the selected AWS Region before choosing Amazon RDS. If the exact version is unavailable as a managed database, host SQL Server 2025 on Amazon EC2. The local Docker configuration below also requires a compatible SQL Server 2025 image.

---

# Task 3: Difference Between Public, Private and Hybrid Cloud

## 1. Public Cloud

Public cloud provides computing services over the internet through providers such as AWS, Microsoft Azure, and Google Cloud.

### Advantages
- Pay only for the resources used.
- Easy scalability.
- No need to maintain physical servers.
- Provides managed cloud services.

### Disadvantages
- Less direct control over physical infrastructure.
- Requires proper configuration of security and access permissions.

### Example

Amazon Web Services (AWS) is a public cloud provider.

## 2. Private Cloud

Private cloud is a cloud environment dedicated to a single organization.

It can be hosted in the organization's own data center or by a service provider.

### Advantages
- Greater control over infrastructure.
- Custom security configurations.
- More control over sensitive data.

### Disadvantages
- Higher infrastructure and maintenance costs.
- Requires additional management resources.
- Scaling may require additional hardware.

### Example

A healthcare organization operates its own private cloud infrastructure to store sensitive patient records.

## 3. Hybrid Cloud

Hybrid cloud combines private cloud infrastructure with public cloud services.

It allows organizations to keep sensitive information in a private environment while using public cloud resources for scalability.

### Advantages
- Combines security and scalability.
- Sensitive data can remain in a private environment.
- Public cloud resources can handle changing workloads.
- Provides flexibility in infrastructure management.

### Disadvantages
- Requires secure connectivity between environments.
- Integration and management can be complex.

## Comparison Table

| Feature | Public Cloud | Private Cloud | Hybrid Cloud |
|---|---|---|---|
| Ownership | Cloud provider | Dedicated to one organization | Combination |
| Cost | Pay-as-you-go options | Higher infrastructure costs | Depends on usage |
| Security control | Configured through provider services | Greater infrastructure control | Shared control |
| Scalability | High | Depends on infrastructure | High |
| Management | Provider manages infrastructure | Organization or provider | Both environments |

## Recommended Model: Hybrid Cloud

Hybrid cloud is recommended for the healthcare group because healthcare information is sensitive and requires strong protection.

### Reasons

1. Sensitive patient information can remain in a secured private environment.
2. Public cloud resources can be used for report generation.
3. AWS containers can scale during month-end demand.
4. Generated reports can be stored in encrypted object storage.
5. Secure connectivity can connect the private database environment to AWS.

The organization should implement encryption, access controls, auditing, and secure network connectivity to protect healthcare information.

---

# Task 4: Create Dockerfile and Docker Compose

## A. Dockerfile

### Objective

Create a Docker image for the C# healthcare report-generation service.

### Project Structure

```text
HealthcareReportService/
│
├── HealthcareReportService.csproj
├── Program.cs
├── Dockerfile
├── docker-compose.yml
└── .env
```

### Dockerfile

```dockerfile
# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /app

# Copy project file
COPY ["HealthcareReportService.csproj", "./"]

# Restore dependencies
RUN dotnet restore "HealthcareReportService.csproj"

# Copy source code
COPY . .

# Publish application
RUN dotnet publish "HealthcareReportService.csproj" \
    -c Release \
    -o /app/publish

# Stage 2: Run the application
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

# Application port
EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080

# Start the application
ENTRYPOINT ["dotnet", "HealthcareReportService.dll"]
```

### Explanation

1. `FROM dotnet/sdk:10.0` provides the .NET SDK required to build the application.
2. `WORKDIR /app` sets the working directory.
3. `COPY` copies the project file into the container.
4. `dotnet restore` downloads the required dependencies.
5. `dotnet publish` builds and publishes the application.
6. The ASP.NET runtime image runs the published application.
7. `EXPOSE 8080` documents the application port.
8. `ENTRYPOINT` starts the C# application.

The Dockerfile uses a multi-stage build to keep the final application image smaller by excluding the SDK and build tools.

## B. Docker Compose

### Objective

Create a Docker Compose file to start the C# application and SQL Server 2025 database together.

### docker-compose.yml

```yaml
services:

  report-service:
    build:
      context: .
      dockerfile: Dockerfile

    container_name: healthcare-report-service

    ports:
      - "8080:8080"

    environment:
      ASPNETCORE_ENVIRONMENT: Development
      ASPNETCORE_HTTP_PORTS: 8080
      ConnectionStrings__DefaultConnection: "Server=db,1433;Database=HealthcareReports;User Id=sa;Password=${SA_PASSWORD};Encrypt=True;TrustServerCertificate=True;"

    depends_on:
      db:
        condition: service_healthy

    restart: unless-stopped

  db:
    image: mcr.microsoft.com/mssql/server:2025-latest

    container_name: healthcare-sql-server

    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: "${SA_PASSWORD}"

    ports:
      - "1433:1433"

    volumes:
      - sqlserver-data:/var/opt/mssql

    healthcheck:
      test:
        - CMD
        - /opt/mssql-tools18/bin/sqlcmd
        - -S
        - localhost
        - -U
        - sa
        - -P
        - "${SA_PASSWORD}"
        - -C
        - -Q
        - "SELECT 1"
      interval: 10s
      timeout: 5s
      retries: 10
      start_period: 30s

    restart: unless-stopped

volumes:
  sqlserver-data:
```

### .env File

Create a `.env` file in the same directory.

```env
SA_PASSWORD=YourStrongPassword123!
```

Use a strong, unique password and do not upload this file to GitHub.

### Explanation of Docker Compose

| Configuration | Purpose |
|---|---|
| `services` | Defines the application and database containers |
| `report-service` | Runs the C# application |
| `db` | Runs SQL Server 2025 |
| `build` | Builds the application image using the Dockerfile |
| `ports` | Maps container ports to the host |
| `environment` | Passes configuration values |
| `depends_on` | Waits for the database health check |
| `volumes` | Preserves database data |
| `restart` | Restarts containers according to the specified policy |
| `healthcheck` | Checks whether the database is ready |

### Commands to Run Docker Compose

Build and start the containers:

```bash
docker compose up --build -d
```

Check running containers:

```bash
docker compose ps
```

View application logs:

```bash
docker compose logs report-service
```

View database logs:

```bash
docker compose logs db
```

Stop containers:

```bash
docker compose down
```

Stop containers and remove the database volume:

```bash
docker compose down -v
```

**Note:** The last command deletes persisted database data. Do not use it if you need to retain your data.

### Important Implementation Notes

- The C# application must implement the database connection using the `DefaultConnection` configuration.
- The project must have a valid `Program.cs` and `HealthcareReportService.csproj`.
- Verify that the SQL Server 2025 container image is available for your platform.
- Verify the `sqlcmd` path in the selected SQL Server image before using the health check.
- This Compose configuration is for local development, not production.
- For production, use managed secrets, secure networking, TLS certificate validation, and restricted database access.

---

# Task 5: How Auto-Scaling Reduces Cost

## What is Auto-Scaling?

Auto-scaling is a cloud feature that automatically increases or decreases computing resources based on application demand.

It helps applications handle changing workloads without requiring the organization to maintain maximum computing capacity all the time.

## Healthcare Report Service Workload

The healthcare group experiences two different workload conditions.

### During Month-End

- A large number of report requests arrive.
- Application demand increases.
- More containers are required.
- Auto-scaling starts additional container instances.
- Reports can be generated efficiently.

### During Normal Days

- The number of report requests decreases.
- Application demand becomes low.
- Unnecessary containers are stopped.
- Resource consumption decreases.
- Infrastructure costs are reduced.

## Cost Comparison

| Period | Without Auto-Scaling | With Auto-Scaling |
|---|---|---|
| Normal days | Full capacity remains running | Reduced container capacity |
| Month-end | Full capacity is running | Additional containers start when required |
| After month-end | Resources may remain unused | Resources scale down |
| Overall cost | Higher idle-resource cost | Lower compute cost during idle periods |

## How AWS Auto-Scaling Helps

Amazon ECS Service Auto Scaling can adjust the desired number of running tasks based on metrics such as CPU utilization or memory utilization.

The organization can also use scheduled scaling to prepare additional capacity before the predictable month-end workload.

### Benefits

1. Reduces unnecessary resource consumption.
2. Handles sudden increases in report requests.
3. Improves application availability during busy periods.
4. Reduces computing costs during idle periods.
5. Uses resources according to actual demand.

### Conclusion

Auto-scaling reduces costs by increasing computing resources during month-end demand and decreasing resources during normal days.

The organization does not need to maintain maximum computing capacity throughout the month.

Database capacity and object storage costs must be managed separately because scaling down application containers does not automatically eliminate those costs.

---

# Final Recommendation

The healthcare group should use container-based deployment with Amazon ECS Fargate for the report-generation service.

A hybrid cloud model is suitable because it allows sensitive healthcare records to remain in a secured private environment while AWS provides scalable computing, object storage, and monitoring services.

Docker and Docker Compose simplify application packaging and local development. SQL Server 2025 stores structured healthcare information, while Amazon S3 stores generated report files.

Auto-scaling helps reduce computing costs by increasing resources during month-end workloads and reducing them when the service is idle.

---

# Final Deliverables Checklist

- [ ] Architecture diagram showing compute, database, object storage, and monitoring.
- [ ] VM versus container deployment comparison.
- [ ] Deployment recommendation with reasons.
- [ ] Public, private, and hybrid cloud comparison.
- [ ] Recommended cloud deployment model.
- [ ] Dockerfile for the C# service.
- [ ] Docker Compose file for the C# service and SQL Server 2025.
- [ ] Qualitative explanation of auto-scaling and cost reduction.
- [ ] Final recommendation note.

---

# Overall Conclusion

The proposed healthcare report-generation solution provides a scalable, secure, and cost-effective approach to managing month-end workloads.

Container-based deployment simplifies application management and supports rapid scaling. Hybrid cloud provides flexibility for protecting sensitive healthcare data. SQL Server 2025 stores structured data, Amazon S3 stores generated reports, and CloudWatch monitors application performance.

By using auto-scaling, the healthcare group can handle month-end report-generation demand without paying for unnecessary computing resources during the rest of the month.