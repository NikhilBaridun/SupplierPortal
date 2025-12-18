using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web;

namespace SupplierPortal.Utility
{
    public class EmailService
    {
        public static void EmailSentWithOTP(int newotp, string UserElId)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(UserElId);
                message.Subject = "Login OTP for Supplier Portal";
                message.Body = "" + newotp + " is the One Time Password(OTP) for registering your supplier portal.DO NOT SHARE OTP WITH ANYONE.";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

            }
        }
        public static void EmailWithForgtPasswrd(string UserElId,string callbackUrl)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(UserElId);
                message.Subject = "Reset Password Link for Supplier Portal";
                message.Body = "Please reset your password by clicking <a href=\"" + callbackUrl + "\">here</a><p>Your reset link expired after 15 minute.</p>";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

            }
        }

        public static void EmailWithVSignup(string UserElId, string FirmName, string CName, string MoNo, string Password, string callbackUrl)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(UserElId);
                message.Subject = "Login Credential for Supplier Portal";
                message.Body = "Hello " + CName + ",<br/><br/>Name of Firm: "
                    + FirmName +
                    "<br />Contact Person Name: "
                    + CName +
                    "<br />Contact Person Mobile : "
                    + MoNo +
                    "<br />UserId : "
                    + UserElId +
                    "<br />Password : "
                    + Password +
                  "<br /><br />Please Click <a href=\"" + callbackUrl + "\">here</a> to proceed further on Vendor Registration<br/><br/><i>This is auto generated mail. Do not reply</i><br /><br />Regards<br /><b>GMM PFaudler</b>";
                // message.Body = "Please Click here to Login <a href=\"" + callbackUrl + "\">here</a>";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

            }
        }

        public static void EmailWithVCreate(string BEmail, string FirmName)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(BEmail);
                message.Subject = "Vendor Registration";
                message.Body = "Hello Buyer,<br/><br/>Vendor has submited registration form with Name of Firm <b>"
                    + FirmName +
                    ". Please verify the details and take appropriate action.</b><br/><br/><i>This is autoganerated mail. Do not reply</i><br /><br />Regards<br /><b>GMM PFaudler</b>";
                // message.Body = "Please Click here to Login <a href=\"" + callbackUrl + "\">here</a>";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

            }
        }

        public static void EmailNotify(string VEmail, string Status)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(VEmail);
                message.Subject = "Vendor Registration";
                message.Body = "Dear Vendor,<br/><br/>Your vendor registration status is <b>"
                    + Status +
                    ".</b><br/><br/><i>This is auto generated mail. Do not reply</i><br /><br />Regards<br /><b>GMM PFaudler</b>";
                // message.Body = "Please Click here to Login <a href=\"" + callbackUrl + "\">here</a>";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

            }
        }

        //supplier create mail
        public static void Mail_CreateProposal(string CTNumbr, string SupMail,string ToName, string Orde_Number, string Item_No, string Description, string Drawing_Number,
        string Revision_Number, string Buyer_Name, string Warehouse, string Qty_Offered, string CreatedDate, string status, string Supplier_ID, string Supplier_Name,
        int? Line_Number, string Sales_Order, string Unit)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(SupMail);
                message.Subject = "Inspection Call Created - IC No-" + CTNumbr + ", BP Code-" + Supplier_ID + ", BP Name-" + Supplier_Name + ", Order No/Line-" + Orde_Number + "/" + Line_Number;
                message.Body = "Dear " + ToName + ",<br/><br/>Inspection Call for Order No:"
                    + Orde_Number + " has been " + status
                    + "<br/><b>Inspection call details : </b>"
                    + "<br/>IC No: " + CTNumbr
                    + "<br/>Item Code: " + Item_No
                    + "<br/>Item Code Description : " + Description
                    + "<br/>Quantity : " + Qty_Offered
                    + "<br/>Unit : " + Unit
                    + "<br/>Drawing No/Drw Rev : " + Drawing_Number + "/" + Revision_Number
                    + "<br/>Buyer Name : " + Buyer_Name
                    + "<br/>Warehouse : " + Warehouse
                    + "<br/>SO : " + Sales_Order +
                  "<br/><br/><i>This is auto generated mail. Do not reply back.</i><br /><br />Regards,<br /><b>GMM Pfaudler</b>";
                // message.Body = "Please Click here to Login <a href=\"" + callbackUrl + "\">here</a>";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

            }
        }

        //buyer/QLTMGR create mail
        public static void Mail_CommonCreateProposal(string CTNumbr, string ToMail, string ToName, string Orde_Number, string Item_No, string Description, string Drawing_Number,
        string Revision_Number, string Buyer_Name, string Warehouse, string Qty_Offered, string CreatedDate, string status, string Supplier_ID, string Supplier_Name,
        int? Line_Number, string Sales_Order, string SPRemarks, string Unit)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(ToMail);
                message.Subject = "Inspection Call Created - IC No-" + CTNumbr + ", BP Code-" + Supplier_ID + ", BP Name-" + Supplier_Name + ", Order No/Line-" + Orde_Number + "/" + Line_Number;
                message.Body = "Dear " + ToName + ",<br/><br/>Inspection Call for Order No:"
                    + Orde_Number + " has been " + status
                    + "<br/><b>Inspection call details : </b>"
                    + "<br/>IC No: " + CTNumbr
                    + "<br/>Item Code: " + Item_No
                    + "<br/>Item Code Description : " + Description
                    + "<br/>Quantity : " + Qty_Offered
                    + "<br/>Unit : " + Unit
                    + "<br/>Drawing No/Drw Rev : " + Drawing_Number + "/" + Revision_Number
                    + "<br/>Buyer Name : " + Buyer_Name
                    + "<br/>Warehouse : " + Warehouse
                    + "<br/>SO : " + Sales_Order
                    + "<br/>Supplier Remarks : " + SPRemarks +
                  "<br/><br/><i>This is auto generated mail. Do not reply back.</i><br /><br />Regards,<br /><b>GMM Pfaudler</b>";
                // message.Body = "Please Click here to Login <a href=\"" + callbackUrl + "\">here</a>";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

            }
        }

        //(QLT Assign or waiver call)
        public static void Mail_QCW_S_AssignProposal(string CTNumbr, string ToMail, string ToName, string Orde_Number, string Item_No, string Description, string Drawing_Number,
        string Revision_Number, string Buyer_Name, string Warehouse, string Qty_Offered, string CreatedDate, string status, string Supplier_ID, string Supplier_Name,
        int? Line_Number, string Sales_Order,string InspPlannedDate,string SPRemarks,string QCRemarks,string Unit)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(ToMail);
                message.Subject = "Inspection Call Update - IC No-" + CTNumbr + ", BP Code-" + Supplier_ID + ", BP Name-" + Supplier_Name + ", Order No/Line-" + Orde_Number+"/"+Line_Number;
                message.Body = "Dear " + ToName + ",<br/><br/>Inspection Call for Order No:"
                    + Orde_Number + " has been " + status
                    + "<br/><b>Inspection call details : </b>"
                    + "<br/>IC No: " + CTNumbr
                    + "<br/>Item Code: " + Item_No
                    + "<br/>Item Code Description : " + Description
                    + "<br/>Quantity : " + Qty_Offered
                    + "<br/>Unit : " + Unit
                    + "<br/>Drawing No/Drw Rev : " + Drawing_Number + "/" + Revision_Number
                    + "<br/>Buyer Name : " + Buyer_Name
                    + "<br/>Warehouse : " + Warehouse
                    + "<br/>SO : " + Sales_Order
                    + "<br/>Created Date : " + CreatedDate
                    + "<br/>Tentative Inspection Planned Date : " + InspPlannedDate
                    + "<br/>Supplier Remarks : " + SPRemarks
                    + "<br/>Quality Remarks : " + QCRemarks +
                  "<br/><br/><i>This is auto generated mail. Do not reply back.</i><br /><br />Regards,<br /><b>GMM Pfaudler</b>";
                // message.Body = "Please Click here to Login <a href=\"" + callbackUrl + "\">here</a>";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

            }
        }
       
        //(QLT Assign or waiver call)
        public static void Mail_QCE_AssignProposal(string CTNumbr, string ToMail, string ToName, string Orde_Number, string Item_No, string Description, string Drawing_Number,
        string Revision_Number, string Buyer_Name, string Warehouse, string Qty_Offered, string CreatedDate, string status,string Supplier_ID, string Supplier_Name,
        int? Line_Number, string Sales_Order,string InspPlannedDate, string SPRemarks, string QCRemarks, string Unit)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(ToMail);
                message.Subject = "Inspection Call Assigned - IC No-"+CTNumbr+", BP Code-"+ Supplier_ID+", BP Name-"+Supplier_Name+ ", Order No/Line-" + Orde_Number + "/" + Line_Number;
                message.Body = "Dear " + ToName + ",<br/><br/>Inspection Call for Order No:"
                    + Orde_Number + " has been " + status
                    + "<br/><b>Inspection call details : </b>"
                    + "<br/>IC No: " + CTNumbr
                    + "<br/>Item Code: " + Item_No
                    + "<br/>Item Code Description : " + Description
                    + "<br/>Quantity : " + Qty_Offered
                    + "<br/>Unit : " + Unit
                    + "<br/>Drawing No/Drw Rev : " + Drawing_Number + "/" + Revision_Number
                    + "<br/>Buyer Name : " + Buyer_Name
                    + "<br/>Warehouse : " + Warehouse
                    + "<br/>SO : " + Sales_Order
                    + "<br/>Created Date : " + CreatedDate
                    + "<br/>Tentative Inspection Planned Date : " + InspPlannedDate
                    + "<br/>Supplier Remarks : " + SPRemarks
                    + "<br/>Quality Remarks : " + QCRemarks +
                  "<br/><br/><i>This is auto generated mail. Do not reply back.</i><br /><br />Regards,<br /><b>GMM Pfaudler</b>";
                // message.Body = "Please Click here to Login <a href=\"" + callbackUrl + "\">here</a>";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

            }
        }

        ///QC Eng response to supplier/buyer/qlt mgr/insp eng
        public static void Mail_QCE_S_AssignProposal(string CTNumbr, string ToMail, string ToName, string Orde_Number, string Item_No, string Description, string Drawing_Number,
        string Revision_Number, string Buyer_Name, string Warehouse, string Qty_Offered, string CreatedDate, string SubjStatus,string BodyStatus, string Supplier_ID, string Supplier_Name,
        int? Line_Number, string Sales_Order, string InspPlannedDate, string SPRemarks, string QCRemarks,string InspRemarks, string Unit)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(ToMail);
                message.Subject = "Inspection Call "+ SubjStatus+" - IC No-" + CTNumbr + ", BP Code-" + Supplier_ID + ", BP Name-" + Supplier_Name + ", Order No/Line-" + Orde_Number + "/" + Line_Number;
                message.Body = "Dear " + ToName + ",<br/><br/>Inspection Call for Order No:"
                    + Orde_Number + " has been " + BodyStatus
                    + "<br/><b>Inspection call details : </b>"
                    + "<br/>IC No: " + CTNumbr
                    + "<br/>Item Code: " + Item_No
                    + "<br/>Item Code Description : " + Description
                    + "<br/>Quantity : " + Qty_Offered
                    + "<br/>Unit : " + Unit
                    + "<br/>Drawing No/Drw Rev : " + Drawing_Number + "/" + Revision_Number
                    + "<br/>Buyer Name : " + Buyer_Name
                    + "<br/>Warehouse : " + Warehouse
                    + "<br/>SO : " + Sales_Order
                    + "<br/>Created Date : " + CreatedDate
                    + "<br/>Tentative Inspection Planned Date : " + InspPlannedDate
                    + "<br/>Supplier Remarks : " + SPRemarks
                    + "<br/>Quality Remarks : " + QCRemarks
                    + "<br/>Inspection Remarks : " + InspRemarks +
                  "<br/><br/><i>This is auto generated mail. Do not reply back.</i><br/><br/>Regards,<br/><b>GMM Pfaudler</b>";
                // message.Body = "Please Click here to Login <a href=\"" + callbackUrl + "\">here</a>";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);
            }
        }

        //QC Eng rework status
        public static void Mail_QCE_Rework_AssignProposal(string CTNumbr, string ToMail, string ToName, string Orde_Number, string Item_No, string Description, string Drawing_Number,
        string Revision_Number, string Buyer_Name, string Warehouse, string Qty_Offered, string CreatedDate, string SubjStatus, string BodyStatus, string Supplier_ID, string Supplier_Name,
        int? Line_Number, string Sales_Order, string InspPlannedDate,string TTLQty, string AcceptedQTY,string RejectedQTY, string ReworkQTY,
        string SPRemarks, string QCRemarks,string InspRemarks, string Unit)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress("notification@gmmpfaudler.com");
                message.To.Add(ToMail);
                message.Subject = "Inspection Call " + SubjStatus + " - IC No-" + CTNumbr + ", BP Code-" + Supplier_ID + ", BP Name-" + Supplier_Name + ", Order No/Line-" + Orde_Number + "/" + Line_Number;
                message.Body = "Dear " + ToName + ",<br/><br/>Inspection Call for Order No:"
                    + Orde_Number + " has been " + BodyStatus
                    + "<br/><b>Inspection call details : </b>"
                    + "<br/>IC No: " + CTNumbr
                    + "<br/>Item Code: " + Item_No
                    + "<br/>Item Code Description : " + Description
                    + "<br/>Quantity : " + Qty_Offered
                    + "<br/>Unit : " + Unit
                    + "<br/>Drawing No/Drw Rev : " + Drawing_Number + "/" + Revision_Number
                    + "<br/>Buyer Name : " + Buyer_Name
                    + "<br/>Warehouse : " + Warehouse
                    + "<br/>SO : " + Sales_Order
                    + "<br/>Created Date : " + CreatedDate
                    + "<br/>Tentative Inspection Planned Date : " + InspPlannedDate 
                    + "<br/>Accepted QTY : " + AcceptedQTY
                    + "<br/>Rejected QTY : " + RejectedQTY
                    + "<br/>Rework QTY : " + ReworkQTY
                    + "<br/>Supplier Remarks : " + SPRemarks
                    + "<br/>Quality Remarks : " + QCRemarks
                    + "<br/>Inspection Remarks : " + InspRemarks +
                    "<br/><br/><i>This is auto generated mail. Do not reply back.</i><br /><br />Regards,<br /><b>GMM Pfaudler</b>"; 
                // message.Body = "Please Click here to Login <a href=\"" + callbackUrl + "\">here</a>";
                message.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
                smtp.Host = "smtp.office365.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("notification@gmmpfaudler.com", "N0t!f!c@t10n");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);
            }
        }
    }
}