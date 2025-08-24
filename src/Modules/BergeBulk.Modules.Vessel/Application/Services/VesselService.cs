using System.Collections;
using BergeBulk.Modules.Users.Application.Projection;
using BergeBulk.Modules.Vessel.Application.DTOs;
using BergeBulk.Modules.Vessel.Application.Interfaces;
using BergeBulk.Modules.Vessel.Application.Projection;
using BergeBulk.Modules.Vessel.Domain.Interfaces;
using BergeBulk.Shared.Base.DTOs;
using BergeBulk.Shared.Helpers;
using Microsoft.Extensions.Logging;

namespace BergeBulk.Modules.Vessel.Application.Services
{
    public class VesselService : IVesselService
    {
        private readonly IVesselRepository _vesselKpiRepository;
        private readonly IStackedVesselService _stackedVesselService;
        private readonly ILogger<VesselService> _logger;

        public VesselService(IVesselRepository vesselKpiRepository, ILogger<VesselService> logger, IStackedVesselService stackedVesselService)
        {
            _vesselKpiRepository = vesselKpiRepository;
            _stackedVesselService = stackedVesselService;
            _logger = logger;
        }

        public async Task<List<VesselDto>> GetVesselChartData(VesselChartFilterDto filter)
        {
            try
            {

                if (filter.ChartType == ChartTypeVessel.Stacked)
                {
                    List<VesselDto> repository = await _stackedVesselService.GetListCostVesselAsync(filter);
                    return repository;
                }
                else
                {

                    // Special Chart for Overall Average KPI
                    if (filter.KpiType == KpiType.OverallKpi)
                    {
                        List<VesselDto> overallResult = await this.GetOverallValue(filter);
                        return overallResult;
                    }

                    if (filter.KpiType == KpiType.OverallAvgVessel)
                    {
                        List<VesselDto> overallAvgVesselResult = await this.GetAverageVesselKpiChart(filter);
                        return overallAvgVesselResult;
                    }

                    if (filter.ChartValue.Equals(ChartValue.Score))
                    {
                        List<VesselSingleChartProjection> repository = await _vesselKpiRepository.GetVesselSingleChart(filter);
                        List<VesselDto> result = repository.Select(r => new VesselDto
                        {
                            Name = r.RangeGroup,
                            LabelValue = [r.RangeGroup],
                            Value = [r.CountData],
                            PercentageValue = [r.Percentage]
                        }).ToList();

                        return result;
                    }
                    else
                    {
                        return await GetAverage(filter);
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve vessel chart data.");
                throw new ApplicationException("Failed to retrieve vessel chart data.", ex);
            }
        }

        public async Task<VesselListVesselDataDto> GetLisstVesselData(VesselChartFilterDto filter)
        {
            try
            {

                if (filter.KpiType == KpiType.OverallAvgVessel)
                {
                    var repository = await _vesselKpiRepository.GetAverageVesselKpiValue(filter);

                    return new VesselListVesselDataDto()
                    {
                        Average = repository.Any() ? repository.Average(v => v.CurrentAverageVesselKpi) : null,
                        Vessels = repository.Select(r => new VesselDataDto
                        {
                            VesselId = r.VesselId,
                            VesselName = r.VesselName,
                            Value = r.CurrentAverageVesselKpi
                        }).ToList()
                    };

                }
                else
                {
                    List<VesselListVesselProjection> repository = await _vesselKpiRepository.GetListVessel(filter);

                    return new VesselListVesselDataDto()
                    {
                        Average = repository.Any() ? repository.Average(v => v.Value) : null,
                        Vessels = repository.Select(r => new VesselDataDto
                        {
                            VesselId = r.VesselId,
                            VesselName = r.VesselName,
                            Value = r.Value
                        }).ToList()
                    };
                }


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve vessel chart data.");
                throw new ApplicationException("Failed to retrieve vessel chart data.", ex);
            }
        }

        public async Task<List<DropdownDto>> GetVesselNameDropdown(GlobalFilterDto vesselName)
        {
            try
            {
                List<VesselNameDropdownProjection> repository = await _vesselKpiRepository.GetVesselNameDropdown(vesselName);
                List<DropdownDto> result = repository.Select(r => new DropdownDto
                {
                    Value = r.VesselId.ToString(),
                    Label = r.VesselName,
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve vessel dropdown data.");
                throw new ApplicationException("Failed to retrieve vessel dropdown data.", ex);
            }
        }

        public async Task<List<DropdownDto>> GetVesselShipyardDropdown(GlobalFilterDto shipyardName)
        {
            try
            {
                List<VesselShipyardDropdownProjection> repository = await _vesselKpiRepository.GetVesselShipyardDropdown(shipyardName);
                List<DropdownDto> result = repository.Select(r => new DropdownDto
                {
                    Value = r.Shipyard,
                    Label = r.Shipyard,
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve vessel dropdown data.");
                throw new ApplicationException("Failed to retrieve vessel dropdown data.", ex);
            }
        }

        public async Task<List<DropdownDto>> GetVesselTypeDropdown(GlobalFilterDto vesselType)
        {
            try
            {
                List<VesselTypeDropdownProjection> repository = await _vesselKpiRepository.GetVesselTypeDropdown(vesselType);
                List<DropdownDto> result = repository.Select(r => new DropdownDto
                {
                    Value = r.VesselType,
                    Label = r.VesselType,
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve vessel dropdown data.");
                throw new ApplicationException("Failed to retrieve vessel dropdown data.", ex);
            }
        }

        public async Task<List<DropdownDto>> GetFleetGroupDropdown(GlobalFilterDto fleetGroup)
        {
            try
            {
                List<VesselFleetGroupDropdownProjection> repository = await _vesselKpiRepository.GetFleetGroupDropdown(fleetGroup);
                List<DropdownDto> result = repository.Select(r => new DropdownDto
                {
                    Value = (r.FleetGroup == null) ? "null" : r.FleetGroup,
                    Label = (r.FleetGroup == null) ? "No Group" : r.FleetGroup,
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve dropdown data.");
                throw new ApplicationException("Failed to retrieve dropdown data.", ex);
            }
        }

        public async Task<List<DropdownDto>> GetVesselSeriesDropdown(SeriesDropdownDto series)
        {
            try
            {

                List<VesselSeriesDropdownProjection> repository = await _vesselKpiRepository.GetVesselSeriesDropdown(series);
                List<DropdownDto> result = new();

                // Check series type with specific requirements
                switch (series.Type)
                {

                    // Fleet Group
                    // Specific req: Value = Fleet Group, but if null, return the string "null" instead
                    case VesselSeriesType.FleetGroup:
                        result = repository.Select(r => new DropdownDto
                        {
                            Label = (r.Series == null) ? "No Group" : r.Series,
                            Value = (r.Series == null) ? "null" : r.Series
                        }).ToList();
                        break;

                    // Vessel Name
                    // Specific req: Value = VesselID, Label = Vessel
                    case VesselSeriesType.VesselName:
                        result = repository.Select(r => new DropdownDto
                        {
                            Label = r.Series,
                            Value = r.Identifier ?? ""
                        }).ToList();
                        break;
                    default:
                        result = repository.Select(r => new DropdownDto
                        {
                            Label = r.Series,
                            Value = r.Series
                        }).ToList();
                        break;
                }


                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve dropdown data");
                throw new ApplicationException("Failed to retrieve dropdown data.", ex);
            }
        }

        public async Task<VesselDetailsDto> GetVesselDetails(VesselDetailsParameterDto parameter)
        {
            try
            {
                VesselDetailsProjection repository = await _vesselKpiRepository.GetVesselDetails(parameter);

                var overallScoresSelectedYear = new List<double?> {
                    (double?) repository.OverallSafetyIndexSelectedYear,
                    (double?) repository.OverallCostIndexSelectedYear,
                    (double?) repository.OverallReliabilityIndexSelectedYear,
                    (double?) repository.OverallQualityIndexSelectedYear

                };

                var overallScoresPreviousYear = new List<double?> {
                    (double?) repository.OverallSafetyIndexPreviouseYear,
                    (double?) repository.OverallCostIndexPreviouseYear,
                    (double?) repository.OverallReliabilityIndexPreviousYear,
                    (double?) repository.OverallQualityIndexPreviousYear
                };


                VesselDetailsDto result = new VesselDetailsDto
                {
                    VesselId = repository.VesselId,
                    VesselName = repository.VesselName,
                    VesselType = repository.VesselType,
                    DeadweightTonnage = repository.DeadweightTonnage,
                    DateBuilt = repository.DateBuilt?.AddDays(1), // Adjusting date to start from the next day
                    DateReceived = repository.DateReceived?.AddDays(1), // Adjusting date to start from the next day
                    SisterVessel = repository.SisterVessel,
                    OverallSafetyIndex = new VesselDetailsOveralYearsDto
                    {
                        SelectedYear = repository.OverallSafetyIndexSelectedYear,
                        PreviouseYear = repository.OverallSafetyIndexSelectedYear - repository.OverallSafetyIndexPreviouseYear,

                    },
                    OverallCostIndex = new VesselDetailsOveralYearsDto
                    {
                        SelectedYear = repository.OverallCostIndexSelectedYear,
                        PreviouseYear = repository.OverallCostIndexSelectedYear - repository.OverallCostIndexPreviouseYear,

                    },
                    OverallReliabilityIndex = new VesselDetailsOveralYearsDto
                    {
                        SelectedYear = repository.OverallReliabilityIndexSelectedYear,
                        PreviouseYear = repository.OverallReliabilityIndexSelectedYear - repository.OverallReliabilityIndexPreviousYear,

                    },
                    OverallQualityIndex = new VesselDetailsOveralYearsDto
                    {
                        SelectedYear = repository.OverallQualityIndexSelectedYear,
                        PreviouseYear = repository.OverallQualityIndexSelectedYear - repository.OverallQualityIndexPreviousYear,
                    },
                    AverageOverallVesselScoring = new VesselDetailsOveralYearsDto
                    {
                        SelectedYear = (decimal?)overallScoresSelectedYear.Average(),
                        PreviouseYear = (decimal?)(overallScoresSelectedYear.Average() - overallScoresPreviousYear.Average())
                    },
                    Shipyard = repository.Shipyard,
                    FleetGroup = repository.FleetGroup,
                    Manager = repository.Manager,
                    SuperIntendent = repository.SuperIntendent
                };

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve vessel data.");
                throw new ApplicationException("Failed to retrieve vessel data.", ex);
            }
        }

        public async Task<VesselDetailsSafetyDto> GetVesselSafetyDetails(VesselDetailsParameterDto paramter)
        {
            try
            {
                var listOfWeight = ConstantValue.WeightList[ConstantValue.SAFETY];

                var queueVesselSafetyDetail = _vesselKpiRepository.GetVesselSafetyDetails(paramter);
                var queueDetailWeight = _vesselKpiRepository.GetVesselDetailsWeight(listOfWeight.ToList(), ConstantValue.TABLE_WEIGHT);

                await Task.WhenAll(queueVesselSafetyDetail, queueDetailWeight);

                VesselSafetyDetailsProjection repository = await queueVesselSafetyDetail;
                List<SafetyWeightProjection> resultWeight = await queueDetailWeight;


                // VesselSafetyDetailsProjection repository = await _vesselKpiRepository.GetVesselSafetyDetails(paramter);
                // var resultWeight = await _vesselKpiRepository.GetVesselDetailsWeight(listOfWeight.ToList(), "safety");

                VesselDetailsSafetyDto result = new VesselDetailsSafetyDto
                {
                    PermanentTotalDisability = repository.PermanentTotalDisability,
                    LostTimeInjuries = repository.LostTimeInjuries,
                    RestrictedWorkingCondition = repository.RestrictedWorkingCondition,
                    MedicalTreatmentCase = repository.MedicalTreatmentCase,
                    FirstAidCase = repository.FirstAidCase,
                    NearMisses = repository.NearMisses,
                    NormPermanentTotalDisability = repository.NormPermanentTotalDisability,
                    NormLostTimeInjuries = repository.NormLostTimeInjuries,
                    NormRestrictedWorkingConditions = repository.NormRestrictedWorkingConditions,
                    NormMedicalTreatmentCase = repository.NormMedicalTreatmentCase,
                    NormFirstAidCase = repository.NormFirstAidCase,
                    NormNearMisses = repository.NormNearMisses,
                    NormPermanentTotalDisabilityWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_ptd")?.Weight,
                    NormLostTimeInjuryWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_lti")?.Weight,
                    NormRestrictedWorkingConditionWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_rwc")?.Weight,
                    NormMedicalTreatmentCaseWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_mtc")?.Weight,
                    NormFirstAidCaseWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_fac")?.Weight,
                    NormNearMissesWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_near_miss")?.Weight,
                    OverallSafetyIndex = repository.OverallSafetyIndex,
                };

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve vessel data.");
                throw new ApplicationException("Failed to retrieve vessel data.", ex);
            }
        }

        public async Task<VesselDetailsCostDto> GetVesselCostDetails(VesselCostDetailsParameterDto paramter)
        {
            try
            {
                List<CostOpexProjection> repository = await _vesselKpiRepository.GetVesselCostDetails(paramter);


                CostOpexProjection dataLastIndex = repository.Last();

                VesselDetailsCostDto result = new VesselDetailsCostDto
                {
                    OpexYears = repository
                        .Select(x => new VesselDetailsCostOpexYears { Opex = x.DailyCost, Year = x.Year }).ToList(),
                    Cagr = dataLastIndex.Cagr * 100,
                    AvgDailyCost = dataLastIndex.AvgDailyCost,
                    PctChange = dataLastIndex.PctChange * 100,
                    NormCagr = dataLastIndex.NormCagr,
                    NormOpex = dataLastIndex.NormOpex,
                    NormPctChange = dataLastIndex.NormPctChange,
                    NormAvgOpex = dataLastIndex.NormAvgOpex,
                    OverallCostIndex = dataLastIndex.OverallCostIndex
                };

                return result;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve vessel data.");
                throw new ApplicationException("Failed to retrieve vessel data.", ex);
            }
        }

        public async Task<VesselDetailsReliabilityDto> GetVesselReliabilityDetails(VesselDetailsParameterDto parameter)
        {
            try
            {
                var listOfWeight = ConstantValue.WeightList[ConstantValue.RELIABILITY];

                var queueVesselDetailReliability = _vesselKpiRepository.GetVesselReliabilityDetails(parameter);
                var queueDetailWeight = _vesselKpiRepository.GetVesselDetailsWeight(listOfWeight.ToList(), ConstantValue.TABLE_WEIGHT);

                await Task.WhenAll(queueVesselDetailReliability, queueDetailWeight);


                VesselReliabilityDetailsProjection repository = await queueVesselDetailReliability;
                List<SafetyWeightProjection> resultWeight = await queueDetailWeight;

                // VesselReliabilityDetailsProjection repository = await _vesselKpiRepository.GetVesselReliabilityDetails(parameter);

                VesselDetailsReliabilityDto result = new VesselDetailsReliabilityDto
                {
                    VesselAge = repository.VesselAge,
                    YearsFromLastDD = repository.YearsFromLastDD,
                    LastDryDocking = repository.LastDryDocking?.AddDays(1),
                    OffhireTotal = repository.OffhireTotal,
                    PmsNonCriticalJobsOverdue = repository.PmsNonCriticalJobsOverdue,
                    PmsCriticalJobsOverdue = repository.PmsCriticalJobsOverdue,
                    PmsTotal = repository.PmsTotal,
                    NormVesselAge = repository.NormVesselAge,
                    NormYearSinceLastDD = repository.NormYearSinceLastDD,
                    NormOffhireTotal = repository.NormOffhireTotal,
                    NormPmsNonCritical = repository.NormPmsNonCritical,
                    NormPmsCritical = repository.NormPmsCritical,
                    NormPmsTotal = repository.NormPmsTotal,
                    OverallReliabilityIndex = repository.OverallReliabilityIndex,
                    NormVesselAgeWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_vessel_age")?.Weight,
                    NormYearSinceLastDDWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_time_since_last_dd")?.Weight,
                    NormOffhireTotalWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_offhire")?.Weight,
                    NormPmsCriticalWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_pms_critical")?.Weight,
                    NormPmsTotalWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_tot_pms")?.Weight,
                };

                return result;
            }
            catch (Exception ex)
            {
                {
                    _logger.LogError(ex, "Failed to retrieve vessel data.");
                    throw new ApplicationException("Failed to retrieve vessel data.", ex);
                }
            }
        }

        public async Task<VesselDetailsQualityDto> GetVesselQualityDetails(VesselDetailsParameterDto parameter)
        {
            try
            {
                var listOfWeight = ConstantValue.WeightList[ConstantValue.QUALITY];

                var queueVesselDetailQuality = _vesselKpiRepository.GetVesselQualityDetails(parameter);
                var queueDetailWeight = _vesselKpiRepository.GetVesselDetailsWeight(listOfWeight.ToList(), ConstantValue.TABLE_WEIGHT);

                await Task.WhenAll(queueVesselDetailQuality, queueDetailWeight);


                VesselQualityDetailsProjection repository = await queueVesselDetailQuality;
                List<SafetyWeightProjection> resultWeight = await queueDetailWeight;


                VesselDetailsQualityDto result = new VesselDetailsQualityDto
                {
                    HighRiskDef = repository.HighRiskDef,
                    DetainedDef = repository.DetainedDef,
                    PrePsc = repository.PrePsc,
                    PrePscInspection = repository.PrePscInspection,
                    PrePscDefPerInspection = repository.PrePscDefPerInspection,
                    NormHighRiskDef = repository.NormHighRiskDef,
                    NormDetainedDef = repository.NormDetainedDef,
                    NormPrePsc = repository.NormPrePsc,
                    NormHighRiskDefWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_high_risk")?.Weight,
                    NormDetainedDefWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_det_def")?.Weight,
                    NormPrePscWeight = resultWeight.FirstOrDefault(x => x.Metric == "norm_pre_psc")?.Weight,
                    OverallQualityIndex = repository.OverallQualityIndex
                };

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve vessel data.");
                throw new ApplicationException("Failed to retrieve vessel data.", ex);
            }
        }

        public async Task<List<VesselDto>> GetAverageVesselKpiChart(VesselChartFilterDto filter)
        {
            try
            {
                var repository = await _vesselKpiRepository.GetAverageVesselKpiChart(filter);

                var result = repository.Select(r => new VesselDto
                {
                    Name = r.RangeGroup,
                    LabelValue = [r.RangeGroup],
                    Value = [r.CountData],
                    PercentageValue = [r.Percentage]
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve vessel data.");
                throw new ApplicationException("Failed to retrieve vessel data.", ex);
            }
        }

        // Get chart data for Average Overall KPI
        public async Task<List<VesselDto>> GetOverallValue(VesselChartFilterDto filter)
        {
            try
            {
                // safety
                var queueSafety = _vesselKpiRepository.GetOverallValue(new VesselChartFilterDto
                {
                    DashboardType = DashboardType.Safety,
                    KpiType = KpiType.OveralSafetyIndex,
                    SpesificKpiTypeValue = filter.SpesificKpiTypeValue,
                    VesselFleetGroup = filter.VesselFleetGroup,
                    VesselId = filter.VesselId,
                    VesselType = filter.VesselType,
                    VesselManager = filter.VesselManager,
                    VesselSuperintendent = filter.VesselSuperintendent,
                    VesselShipyard = filter.VesselShipyard,
                    Year = filter.Year
                });

                // cost
                var queueCost = _vesselKpiRepository.GetOverallValue(new VesselChartFilterDto
                {
                    DashboardType = DashboardType.Cost,
                    KpiType = KpiType.OverallCostIndex,
                    SpesificKpiTypeValue = filter.SpesificKpiTypeValue,
                    VesselFleetGroup = filter.VesselFleetGroup,
                    VesselId = filter.VesselId,
                    VesselType = filter.VesselType,
                    VesselManager = filter.VesselManager,
                    VesselSuperintendent = filter.VesselSuperintendent,
                    VesselShipyard = filter.VesselShipyard,
                    Year = filter.Year
                });

                // reliability
                var queueReability = _vesselKpiRepository.GetOverallValue(new VesselChartFilterDto
                {
                    DashboardType = DashboardType.Reliability,
                    KpiType = KpiType.OverallReliabilityIndex,
                    SpesificKpiTypeValue = filter.SpesificKpiTypeValue,
                    VesselFleetGroup = filter.VesselFleetGroup,
                    VesselId = filter.VesselId,
                    VesselType = filter.VesselType,
                    VesselManager = filter.VesselManager,
                    VesselSuperintendent = filter.VesselSuperintendent,
                    VesselShipyard = filter.VesselShipyard,
                    Year = filter.Year
                });

                // quality
                var queueQuality = _vesselKpiRepository.GetOverallValue(new VesselChartFilterDto
                {
                    DashboardType = DashboardType.Quality,
                    KpiType = KpiType.OverallQualityIndex,
                    SpesificKpiTypeValue = filter.SpesificKpiTypeValue,
                    VesselFleetGroup = filter.VesselFleetGroup,
                    VesselId = filter.VesselId,
                    VesselType = filter.VesselType,
                    VesselManager = filter.VesselManager,
                    VesselSuperintendent = filter.VesselSuperintendent,
                    VesselShipyard = filter.VesselShipyard,
                    Year = filter.Year
                });


                await Task.WhenAll(queueSafety, queueCost, queueReability, queueQuality);


                var safety = await queueSafety;
                var cost = await queueCost;
                var reliability = await queueReability;
                var quality = await queueQuality;


                return new List<VesselDto>
                {
                    new VesselDto
                    {
                        Name = "Safety",
                        LabelValue = ["Safety"],
                        Value = [safety.OverallValue],
                        PercentageValue = [safety.CountData]
                    },
                    new VesselDto
                    {
                        Name = "Cost",
                        LabelValue = ["Cost"],
                        Value = [cost.OverallValue],
                        PercentageValue = [cost.CountData]
                    },
                    new VesselDto
                    {
                        Name = "Reliability",
                        LabelValue = ["Reliability"],
                        Value = [reliability.OverallValue],
                        PercentageValue = [reliability.CountData]
                    },
                    new VesselDto
                    {
                        Name = "Quality",
                        LabelValue = ["Quality"],
                        Value = [quality.OverallValue],
                        PercentageValue = [quality.CountData]
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve data.");
                throw new ApplicationException("Failed to retrieve data.", ex);
            }
        }

        // Get Average Data for Chart Setting when ChartValue = Average
        public async Task<List<VesselDto>> GetAverage(VesselChartFilterDto filter)
        {
            var isAvg = filter.XAxisType.Equals(ChartValue.Average.ToString());
            SeriesDropdown seriesType;
            var series = string.Empty;
            var seriesValues = new List<string>();

            if (isAvg) // if  XAixs is avg then get Series using YAxisType 
            {
                series = filter.YAxisType;
                seriesValues = filter.YAxisSelected;
            }
            else // else then use XAxisType as Series
            {
                series = filter.XAxisType;
                seriesValues = filter.XAxisSelected;
            }

            switch (series.ToLower())
            {
                case "fleetgroup":
                    seriesType = SeriesDropdown.FleetGroup;
                    filter.VesselFleetGroup = seriesValues;
                    break;
                case "manager":
                    seriesType = SeriesDropdown.Manager;
                    filter.VesselManager = seriesValues;
                    break;
                case "shipyard":
                    seriesType = SeriesDropdown.Shipyard;
                    filter.VesselShipyard = seriesValues;
                    break;
                case "superintendent":
                    seriesType = SeriesDropdown.Superintendent;
                    filter.VesselSuperintendent = seriesValues;
                    break;
                case "vesselname":
                    seriesType = SeriesDropdown.VesselName;
                    filter.VesselId = seriesValues;
                    break;
                case "vesseltype":
                    seriesType = SeriesDropdown.VesselType;
                    filter.VesselType = seriesValues;
                    break;
                default:
                    throw new ArgumentException("Invalid series for average chart.");
            }

            if (seriesType == SeriesDropdown.FleetGroup)
            {
                var result = await GetAverageBySeries(needOther: seriesValues.Count < 4, seriesType, filter);
                return result.Select(r => new VesselDto
                {
                    Name = string.IsNullOrEmpty(r.Name) ? "No Group" : r.Name,
                    LabelValue = [string.IsNullOrEmpty(r.Name) ? "No Group" : r.Name],
                    Value = r.Value,
                }).ToList();
            }
            else
            {
                return await GetAverageBySeries(needOther: seriesValues.Count < 5, seriesType, filter);
            }

        }

        private async Task<List<VesselDto>> GetAverageBySeries(bool needOther, SeriesDropdown seriesType, VesselChartFilterDto filter)
        {
            if (needOther)
            {
                var queueVesselAvgValue = _vesselKpiRepository.GetAvgValue(seriesType, filter);
                var queueOtherVesselAvgValue = _vesselKpiRepository.GetOtherAvgValue(seriesType, filter);

                await Task.WhenAll(queueVesselAvgValue, queueOtherVesselAvgValue);

                var repositoryAvg = await queueVesselAvgValue;
                var repositoryOther = await queueOtherVesselAvgValue;

                List<VesselDto> result = repositoryAvg.Select(r => new VesselDto
                {
                    Name = r.Series,
                    LabelValue = [r.Series],
                    Value = [r.AverageValue]
                }).ToList();

                if (result == null)
                    result = new List<VesselDto>();

                result.Add(new VesselDto
                {
                    Name = repositoryOther.Series,
                    LabelValue = [repositoryOther.Series],
                    Value = [repositoryOther.AverageValue]
                });

                return result;
            }
            else
            {
                var repositoryAvg = await _vesselKpiRepository.GetAvgValue(seriesType, filter); ;

                List<VesselDto> result = repositoryAvg.Select(r => new VesselDto
                {
                    Name = r.Series,
                    LabelValue = [r.Series],
                    Value = [r.AverageValue]
                }).ToList();

                return result;
            }
        }
    }
}
