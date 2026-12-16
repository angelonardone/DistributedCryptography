using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using com.genexus;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.WebControls;
using GeneXus.Http;
using GeneXus.Procedure;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Threading;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.wallet {
   public class startrubyhsm : GXProcedure
   {
      public startrubyhsm( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public startrubyhsm( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_walletName ,
                           string aP1_password ,
                           string aP2_code ,
                           out string aP3_error ,
                           out string aP4_message )
      {
         this.AV20walletName = aP0_walletName;
         this.AV14password = aP1_password;
         this.AV8code = aP2_code;
         this.AV9error = "" ;
         this.AV12message = "" ;
         initialize();
         ExecuteImpl();
         aP3_error=this.AV9error;
         aP4_message=this.AV12message;
      }

      public string executeUdp( string aP0_walletName ,
                                string aP1_password ,
                                string aP2_code ,
                                out string aP3_error )
      {
         execute(aP0_walletName, aP1_password, aP2_code, out aP3_error, out aP4_message);
         return AV12message ;
      }

      public void executeSubmit( string aP0_walletName ,
                                 string aP1_password ,
                                 string aP2_code ,
                                 out string aP3_error ,
                                 out string aP4_message )
      {
         this.AV20walletName = aP0_walletName;
         this.AV14password = aP1_password;
         this.AV8code = aP2_code;
         this.AV9error = "" ;
         this.AV12message = "" ;
         SubmitImpl();
         aP3_error=this.AV9error;
         aP4_message=this.AV12message;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV9error = "";
         AV12message = "";
         if ( ! new GeneXus.Programs.wallet.islocalrequest(context).executeUdp( ) )
         {
            AV9error = "The HSM on Ruby can be started only on the computer where the application runs";
            cleanup();
            if (true) return;
         }
         GXt_SdtWalletInfo1 = AV19walletInfo;
         new GeneXus.Programs.wallet.selectwalletbyname(context ).execute(  AV20walletName, out  GXt_SdtWalletInfo1) ;
         AV19walletInfo = GXt_SdtWalletInfo1;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV19walletInfo.gxTpr_Walletname)) || ( StringUtil.StrCmp(AV19walletInfo.gxTpr_Keystorage, "Ruby") != 0 ) )
         {
            AV9error = "This is not a Ruby wallet";
            cleanup();
            if (true) return;
         }
         new GeneXus.Programs.wallet.unlockrubywallet(context ).execute(  AV14password,  AV8code, out  AV9error) ;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV9error)) )
         {
            cleanup();
            if (true) return;
         }
         AV10HSMconfigSDT.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "hsm.dat", out  AV15readError), null);
         if ( ! AV10HSMconfigSDT.gxTpr_Isactive || ! AV10HSMconfigSDT.gxTpr_Onruby )
         {
            AV9error = "The HSM of this wallet does not live on Ruby: on its HSM page, activate it and choose The HSM lives on Ruby";
         }
         else if ( String.IsNullOrEmpty(StringUtil.RTrim( AV10HSMconfigSDT.gxTpr_Apikey)) )
         {
            AV9error = "The HSM has no API key: make one on the HSM page (Regenerate API key)";
         }
         else
         {
            GXt_SdtWallet2 = AV18wallet;
            new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet2) ;
            AV18wallet = GXt_SdtWallet2;
            AV21walletTypeText = AV18wallet.gxTpr_Wallettype;
            AV13networkTypeText = AV18wallet.gxTpr_Networktype;
            AV11json = AV16rubyProcessor.hsmenter(StringUtil.Trim( AV18wallet.gxTpr_Rubydevice), AV13networkTypeText, AV10HSMconfigSDT.gxTpr_Apikey, AV21walletTypeText);
            AV17rubyResult.FromJSonString(AV11json, null);
            if ( AV17rubyResult.gxTpr_Success )
            {
               AV12message = StringUtil.Format( "The HSM runs on Ruby (key generation %1). Ruby now works only as the HSM, until it restarts or is unplugged. The wallet was closed.", StringUtil.Trim( StringUtil.Str( (decimal)(AV17rubyResult.gxTpr_Current), 10, 0)), "", "", "", "", "", "", "", "");
            }
            else
            {
               if ( AV17rubyResult.gxTpr_Cancelled )
               {
                  AV9error = "Declined on Ruby: the HSM did not start";
               }
               else
               {
                  AV9error = "Ruby: " + StringUtil.Trim( AV17rubyResult.gxTpr_Error);
               }
            }
         }
         AV10HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
         cleanup();
      }

      public override void cleanup( )
      {
         CloseCursors();
         if ( IsMain )
         {
            context.CloseConnections();
         }
         ExitApp();
      }

      public override void initialize( )
      {
         AV9error = "";
         AV12message = "";
         AV19walletInfo = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         GXt_SdtWalletInfo1 = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         AV10HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
         AV15readError = "";
         AV18wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet2 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV21walletTypeText = "";
         AV13networkTypeText = "";
         AV11json = "";
         AV16rubyProcessor = new GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor(context);
         AV17rubyResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         /* GeneXus formulas. */
      }

      private string AV20walletName ;
      private string AV14password ;
      private string AV8code ;
      private string AV15readError ;
      private string AV11json ;
      private string AV9error ;
      private string AV12message ;
      private string AV21walletTypeText ;
      private string AV13networkTypeText ;
      private GeneXus.Programs.wallet.SdtWalletInfo AV19walletInfo ;
      private GeneXus.Programs.wallet.SdtWalletInfo GXt_SdtWalletInfo1 ;
      private GeneXus.Programs.hsm.SdtHSMconfigSDT AV10HSMconfigSDT ;
      private GeneXus.Programs.wallet.SdtWallet AV18wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet2 ;
      private GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor AV16rubyProcessor ;
      private GeneXus.Programs.wallet.SdtRubyResult AV17rubyResult ;
      private string aP3_error ;
      private string aP4_message ;
   }

}
