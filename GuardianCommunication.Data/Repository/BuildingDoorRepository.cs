using System.Collections.Generic;
using System.Data;
using System.Text;
using Dapper;
using GuardianCommunication.Shared.Definition;
using GuardianCommunication.Shared.Dto;
using GuardianCommunication.Shared.ExtensionsAndUtilities;
using GuardianCommunication.Shared.Filter;
using GuardianCommunication.Shared.SearchDataWrapper;
using GuardianCommunication.Shared.SharedSettings;

namespace GuardianCommunication.Data.Repository
{

    public interface IBuildingDoorRepository
    {
        List<DtoBuildingDoorFullInfo> Search(PagingData<BuildingDoorFilter, BuildingDoorSortEnumeration> searchInfo);
    }


    public class BuildingDoorRepository : BaseRepository, IBuildingDoorRepository
    {

        public BuildingDoorRepository(ConnectionConfiguration connectionConfig) : base(connectionConfig)
        { }

        #region Command Strings

        private static readonly Dictionary<BuildingDoorSortEnumeration, string> MapSortEnumToFieldName =
            new Dictionary<BuildingDoorSortEnumeration, string>()
            {
                { BuildingDoorSortEnumeration.Id, "bd.[Id]" },
                { BuildingDoorSortEnumeration.DoorNumber, "bd.[DoorNumber]" },
            };


        private const string SelectFullInfo =
            @"
            SELECT
                  bd.*
                , COALESCE(rd.[BuildingId], rc.[BuildingId])   AS ReaderBuildingId
            FROM [core].[BuildingDoor] AS bd
                LEFT JOIN [core].[Device] AS rd ON rd.[Id] = bd.[ReaderDeviceId]
                LEFT JOIN [core].[Camera] AS rc ON rc.[Id] = bd.[ReaderCameraId]
            WHERE  1 = 1
                    {0}    -- Search
            {1}    -- Order By
            ";

        private const string SelectFullInfoWithPaging =
            @"
            SELECT tmp.*
            FROM
            (
                SELECT    ROW_NUMBER() OVER ({1}) AS RowNumber
                      , bd.*
                      , COALESCE(rd.[BuildingId], rc.[BuildingId])   AS ReaderBuildingId
                FROM [core].[BuildingDoor] AS bd
                    LEFT JOIN [core].[Device] AS rd ON rd.[Id] = bd.[ReaderDeviceId]
                    LEFT JOIN [core].[Camera] AS rc ON rc.[Id] = bd.[ReaderCameraId]
                WHERE  1 = 1
                        {0}    -- Search
            ) tmp
            {2}    -- Paging
        ";

        #endregion


        #region Private Methods

        private static string GetSearchClause(BuildingDoorFilter filter)
        {
            var sb = new StringBuilder();
            if (filter != null)
            {
                if (filter.Ids.IsCollectionNotNullOrEmpty())
                {
                    sb.AppendLine($" AND bd.[Id] IN @{nameof(filter.Ids)}");
                }
                if (filter.DeviceIds.IsCollectionNotNullOrEmpty())
                {
                    sb.AppendLine($" AND bd.[DeviceId] IN @{nameof(filter.DeviceIds)}");
                }
                if (filter.IsActive.HasValue)
                {
                    sb.AppendLine($" AND bd.[IsActive] = @{nameof(filter.IsActive)}");
                }
            }

            return sb.ToString();

        }

        #endregion


        public List<DtoBuildingDoorFullInfo> Search(PagingData<BuildingDoorFilter, BuildingDoorSortEnumeration> searchInfo)
        {
            using (var connection = GetConnection())
            {
                string commandText;
                if (searchInfo != null)
                {
                    var whereClause = GetSearchClause(searchInfo.Filter);
                    var orderByClause = searchInfo.GetNormalSortString(MapSortEnumToFieldName);
                    var pagingClause = searchInfo.GetRowNumberClause("tmp", ServiceConstants.RowNumberColumnName);
                    var searchType = searchInfo.GetSearchType();
                    commandText = searchType == SearchTypeEnumeration.SimpleSearch
                        ? SelectFullInfo.FormatInvariantCulture(whereClause, orderByClause)
                        : SelectFullInfoWithPaging.FormatInvariantCulture(whereClause, orderByClause, pagingClause);
                    return connection.Query<DtoBuildingDoorFullInfo>(commandText, searchInfo.Filter
                        , commandType: CommandType.Text, commandTimeout: ConnectionConfig.CommandTimeout).AsList();
                }

                commandText = SelectFullInfo.FormatInvariantCulture(string.Empty, string.Empty);
                return (connection.Query<DtoBuildingDoorFullInfo>(commandText,
                    commandType: CommandType.Text, commandTimeout: ConnectionConfig.CommandTimeout)).AsList();
            }
        }

    }
}
