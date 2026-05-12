using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HealthCare.Models.response;
using NetTopologySuite.Geometries;

namespace HealthCare.Models
{
    //[Table("Properties")]
    //public class Property
    //{
    //    [Key]
    //    public long? PropertyId { get; set; }
    //    public string NameEn { get; set; } = null!;
    //    public string NameKh { get; set; } = null!;
    //    public string? PropertyType { get; set; }
    //    public string? Address { get; set; }
    //    public double Latitude { get; set; }
    //    public double Longitude { get; set; }
    //    public long? rating { get; set; }
    //    public int? reviews { get; set; }
    //    public int? StartYear { get; set; }
    //    public string? Description { get; set; }
    //    [NotMapped]
    //    public Microsoft.SqlServer.Types.SqlGeography? Location { get; set; }

    //    //[NotMapped]
    //    //public double? DistanceKm { get; set; }
    //    [NotMapped]
    //    public double DistanceInKm { get; set; }

    //    public DateTime? CreatedAt { get; set; }
    //    public bool? IsActive { get; set; }

    //    public ICollection<PropertyReview>? Reviews { get; set; }
    //}


    [Table("Properties")]
    public class Property
    {
        [Key]
        public long? PropertyId { get; set; }
        [Column("org_edu_id")]
        public long? OrgEduId { get; set; }
        [Column("org_id")]
        public long? OrgId { get; set; }
        [Column("org_edu_type_id")]
        public long? OrgEduTypeId { get; set; }
        [Column("org_edu_code")]
        public long? OrgEduCode { get; set; }
        [Column("org_edu_name_kh")]
        public string? OrgEduNameKh { get; set; }
        [Column("org_edu_name_en")]
        public string? OrgEduNameEn { get; set; }

        [Column("province_code")]
        public long? ProvinceCode { get; set; }
        [Column("province_name_khmer")]
        public string? ProvinceNameKhmer { get; set; }
        [Column("province_name_en")]
        public string? ProvinceNameEn { get; set; }
        [Column("district_code")]
        public long? DistrictCode { get; set; }
        [Column("district_name_khmer")]
        public string? DistrictNameKhmer { get; set; }
        [Column("district_name_en")]
        public string? DistrictNameEn { get; set; }
        [Column("commune_code")]
        public long? CommuneCode { get; set; }
        [Column("commune_name_khmer")]
        public string? CommuneNameKhmer { get; set; }
        [Column("commune_name_en")]
        public string? CommuneNameEn { get; set; }
        [Column("village_code")]
        public long? VillageCode { get; set; }
        [Column("village_name_khmer")]
        public string? VillageNameKhmer { get; set; }
        [Column("village_name_en")]
        public string? VillageNameEn { get; set; }
        [Column("building_total")]
        public long? BuildingTotal { get; set; }
        [Column("room_total")]
        public long? RoomTotal { get; set; }
        [Column("class_total")]
        public long? ClassTotal { get; set; }
        [Column("edu_level")]
        public string? EduLevel { get; set; }
        [Column("other")]
        public string? Other { get; set; }
        [Column("create_by")]
        public string? CreateBy { get; set; }
        [Column("create_date")]
        public DateTime? CreateDate { get; set; }
        [Column("update_by")]
        public string? UpdateBy { get; set; }
        [Column("update_date")]
        public DateTime? UpdateDate { get; set; }
        [Column("delete_by")]
        public string? DeleteBy { get; set; }
        [Column("delete_date")]
        public DateTime? DeleteDate { get; set; }
        [Column("authorize_by")]
        public string? AuthorizeBy { get; set; }
        [Column("lat")]
        public double Lat { get; set; }
        [Column("lng")]
        public double Lng { get; set; }

        [NotMapped]
        public Point? Location { get; set; }

        //[NotMapped]
        //public Microsoft.SqlServer.Types.SqlGeography? Location { get; set; }

        [NotMapped]
        public double DistanceInKm { get; set; }

        public int? Distance { get; set; }
        public string? Description { get; set; }

        public long? Rating { get; set; }
        public int? reviews { get; set; }

        public int? StartYear { get; set; }

        [Column("is_active")]
        public bool? IsActive { get; set; }
        [Column("is_delete")]
        public bool? IsDelete { get; set; }
        [Column("request_room")]
        public int? RequestRoom { get; set; }
        [Column("school_type_id")]
        public int? SchoolTypeId { get; set; }
        [Column("is_completed")]
        public bool? IsCompleted { get; set; }

        public string? PropertyType { get; set; }
        public bool? Favorite { get; set; }
        public string? image { get; set; }

        public ICollection<PropertyReview>? Reviews { get; set; }
    }


    public class PropertyViewDto
    {
        public long? PropertyId { get; set; }
        public string? OrgEduNameKh { get; set; }
        public string? OrgEduNameEn { get; set; }
        public string? addressEn { get; set; }
        public string? addressKh { get; set; }
    }

    public class UpdatePropertySpecialistsRequest
    {
        public long? PropertyId { get; set; }
        public List<int> DepartmentIds { get; set; } = new();
    }


    public class CreatePropertyRequest
    {
        //public long? org_id { get; set; }
        //public long? org_edu_id { get; set; }
        //public long? org_edu_type_id { get; set; }
        public string? org_edu_name_kh { get; set; }
        public string? org_edu_name_en { get; set; }
        public long? province_code { get; set; }
        public string? province_name_khmer { get; set; }
        public string? province_name_en { get; set; }
        public long? district_code { get; set; }
        public string? district_name_khmer { get; set; }
        public string? district_name_en { get; set; }
        public long? commune_code { get; set; }
        public string? commune_name_khmer { get; set; }
        public string? commune_name_en { get; set; }
        public long? village_code { get; set; }
        public string? village_name_khmer { get; set; }
        public string? village_name_en { get; set; }
        public double lat { get; set; }
        public double lng { get; set; }
        //public long? building_total { get; set; }
        //public long? room_total { get; set; }
        //public long? class_total { get; set; }
        //public bool? is_active { get; set; }
        //public bool? is_delete { get; set; }
        public int? StartYear { get; set; }
        public string? PropertyType { get; set; }
        public string? Description { get; set; }
        //public DateTime create_date { get; set; }
    }


}

