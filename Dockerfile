FROM ://microsoft.com AS build
WORKDIR /src
COPY ["LabChemicalManager/LabChemicalManager.csproj", "LabChemicalManager/"]
RUN dotnet restore "LabChemicalManager/LabChemicalManager.csproj"
COPY . .
WORKDIR "/src/LabChemicalManager"
RUN dotnet build "LabChemicalManager.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LabChemicalManager.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM ://microsoft.com AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LabChemicalManager.dll"]
