using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Hindustancopperlimited.Models
{
    public class AdvId99_CandidateDetailsInterview_139
    {
        [Key]
        public int? Pk_int_CandidateRegistrationID { get; set; }
        public int? fk_advertisementid { get; set; }
        public string Postname { get; set; }
        public int? fk_diciplineid { get; set; }
        public string DisciplineName { get; set; }
        //public int? Pk_int_CandidateRegistrationID { get; set; }
        public int? fk_CandidateId { get; set; }
        public string strApplicantName { get; set; }
        public string strDomicilestate { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? dtDOB { get; set; }
        public string strFatherName { get; set; }
        public string strEmail { get; set; }
        public string strNationality { get; set; }
        public string strGender { get; set; }
        public string strCategory { get; set; }
        public string strMaritalStatus { get; set; }
        public string strPWD { get; set; }
        public string strExserviceMan { get; set; }
        public string strInternalCandidate { get; set; }
        public string strEmployedIn { get; set; }
        public string strCorrespondenceAddress { get; set; }
        public string strState { get; set; }
        public string strDistrict { get; set; }
        public string strNearestPostOffice { get; set; }
        public string strNearestPoliceStation { get; set; }
        public string strNearestRailwaystation { get; set; }
        public string strPin { get; set; }
        public string strTelephone { get; set; }
        public string strMobileNo { get; set; }
        public string strPermanentAddress { get; set; }
        public string strPermanentState { get; set; }
        public string strPermanentDistrict { get; set; }
        public string strPermanentNearestPostOffice { get; set; }
        public string strPermanentNearestPoliceStation { get; set; }
        public string strPermanentNearestRailwayStation { get; set; }
        public string strPermanentPinCode { get; set; }
        public string strPermanentTelephoneNo { get; set; }
        public string strPermanentMobile1 { get; set; }
        public DateTime? dt_updatedate { get; set; }
        public DateTime? dt_entrydate { get; set; }
        //public string isactive { get; set; }
        public string strsubcaste { get; set; }
        public string strcertificateno { get; set; }
        public DateTime? dt_certificateissuedate { get; set; }
        public string strcertificateissue { get; set; }
        public string strexservicemanno { get; set; }
        //public string fk_domicilestateid { get; set; }
        public string strtypeofdisable { get; set; }
        public string strcertificateno1 { get; set; }
        public DateTime? dt_certificateissuedate1 { get; set; }
        public string strcertificateissue1 { get; set; }
        public string stremployeecode { get; set; }
        public string strgrade { get; set; }
        public string strplaceposting { get; set; }
        public string strpresentdesignation { get; set; }
        public DateTime? dt_presententrydate { get; set; }
        public string strapplyproper { get; set; }
        public int? fk_postid { get; set; }
        public string strApplicationNo { get; set; }
        public int? fk_advertiseid { get; set; }
        //public string str_acknowledgementno { get; set; }
        public int? Fk_unitid { get; set; }

        public string strAadharNo { get; set; }
        public string strMotherName { get; set; }
        public string strSpouseName { get; set; }
        public string strAlternate_EmaiID { get; set; }
        public string strPANNo { get; set; }
        public string strFinalSubmit { get; set; }
        public DateTime? dtFinalSubmitDate { get; set; }
        public string strSportsperson { get; set; }
        public long? Rollno { get; set; }
        //   public string ExamTime { get; set; }
        public string EXAM_CENTRE { get; set; }
        public string Venue_Address1 { get; set; }
        public string Venue_Address2 { get; set; }
        public string Venue_Address3 { get; set; }
        public string Venue_Address4 { get; set; }
        public string Venue_State { get; set; }
        public int? Venue_Code { get; set; }
        public DateTime Exam_Date { get; set; }
        public DateTime Exam_Time { get; set; }
        public string Exam_day { get; set; }
        public int? Password { get; set; }
        public string Post { get; set; }
        public string DISABLITY_TYPE { get; set; }
        public string CATEGORY { get; set; }
        public string GENDER { get; set; }
        public string FATHER_NAME { get; set; }
        public DateTime DOB { get; set; }
        public string POST_DISCIPLINE { get; set; }
        public string POST_APPLIED { get; set; }
        public string CANDIDATE_NAME { get; set; }
        public string VnExam_Time { get; set; }
        public string VnExam_Date { get; set; }
        public int? Candidate_ID { get; set; }

        public string PostNameandCadre { get; set; }
        public string Report_Time { get; set; }
        public string Date { get; set; }

        //public string strScribe { get; set; }

      //  public int Questions_Attempted { get; set; }

        //public int Question_NotAttempted { get; set; }

      //  public int Correct_Answer { get; set; }


       // public int Incorrect_Answer { get; set; }


        //public int Questions_Attempted1 { get; set; }

        //public int Question_NotAttempted1 { get; set; }


  //   public int Correct_Answer1 { get; set; }

    //    public int Incorrect_Answer1 { get; set; }

      //  public int Question_Cancelled1 { get; set; }

        //public decimal Marks_1 { get; set; }

        //public decimal Marks_2 { get; set; }

        //public decimal TotalMarks { get; set; }


        //public decimal cut_ur { get; set; }


        //public decimal? cut_OBC { get; set; }

        //public decimal? cut_SC { get; set; }


        //public  decimal? cut_ST { get; set; }


        //public int ResultPerformaStatus { get; set; }
        

        //public decimal? cut_Ews { get; set; }


        //public string Remark { get; set; }





    }
}