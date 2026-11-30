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
   public class createtrezorwallet : GXProcedure
   {
      public createtrezorwallet( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public createtrezorwallet( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_walletName ,
                           string aP1_networkType ,
                           string aP2_walletType ,
                           string aP3_device ,
                           string aP4_newPass ,
                           string aP5_authenticatorBase32 ,
                           out string aP6_error )
      {
         this.AV19walletName = aP0_walletName;
         this.AV13networkType = aP1_networkType;
         this.AV20walletType = aP2_walletType;
         this.AV9device = aP3_device;
         this.AV15newPass = aP4_newPass;
         this.AV8authenticatorBase32 = aP5_authenticatorBase32;
         this.AV10error = "" ;
         initialize();
         ExecuteImpl();
         aP6_error=this.AV10error;
      }

      public string executeUdp( string aP0_walletName ,
                                string aP1_networkType ,
                                string aP2_walletType ,
                                string aP3_device ,
                                string aP4_newPass ,
                                string aP5_authenticatorBase32 )
      {
         execute(aP0_walletName, aP1_networkType, aP2_walletType, aP3_device, aP4_newPass, aP5_authenticatorBase32, out aP6_error);
         return AV10error ;
      }

      public void executeSubmit( string aP0_walletName ,
                                 string aP1_networkType ,
                                 string aP2_walletType ,
                                 string aP3_device ,
                                 string aP4_newPass ,
                                 string aP5_authenticatorBase32 ,
                                 out string aP6_error )
      {
         this.AV19walletName = aP0_walletName;
         this.AV13networkType = aP1_networkType;
         this.AV20walletType = aP2_walletType;
         this.AV9device = aP3_device;
         this.AV15newPass = aP4_newPass;
         this.AV8authenticatorBase32 = aP5_authenticatorBase32;
         this.AV10error = "" ;
         SubmitImpl();
         aP6_error=this.AV10error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_char1 = AV10error;
         new GeneXus.Programs.wallet.checkwalletcreation(context ).execute(  AV19walletName, out  GXt_char1) ;
         AV10error = GXt_char1;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV10error)) )
         {
            cleanup();
            if (true) return;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV9device)) )
         {
            AV10error = "Choose the Trezor (press Find Trezor)";
            cleanup();
            if (true) return;
         }
         if ( ( StringUtil.StrCmp(AV20walletType, "BIP44") != 0 ) && ( StringUtil.StrCmp(AV20walletType, "BIP49") != 0 ) && ( StringUtil.StrCmp(AV20walletType, "BIP84") != 0 ) && ( StringUtil.StrCmp(AV20walletType, "BIP86") != 0 ) )
         {
            AV10error = "Choose the type of the wallet: BIP44, BIP49, BIP84 or BIP86";
            cleanup();
            if (true) return;
         }
         AV14networkTypeText = AV13networkType;
         AV21walletTypeText = AV20walletType;
         AV12json = AV16trezorProcessor.getpublicinfo(StringUtil.Trim( AV9device), AV14networkTypeText, AV21walletTypeText);
         AV17trezorResult.FromJSonString(AV12json, null);
         if ( ! AV17trezorResult.gxTpr_Success )
         {
            AV10error = "Trezor: " + StringUtil.Trim( AV17trezorResult.gxTpr_Error);
            cleanup();
            if (true) return;
         }
         AV11extendeSecretAndAuthenticator.gxTpr_Networktype = AV13networkType;
         AV11extendeSecretAndAuthenticator.gxTpr_Authenticatorbase32 = StringUtil.Trim( AV8authenticatorBase32);
         AV18wallet.gxTpr_Walletname = AV19walletName;
         AV18wallet.gxTpr_Networktype = AV13networkType;
         AV18wallet.gxTpr_Wallettype = AV20walletType;
         AV18wallet.gxTpr_Keystorage = "Trezor";
         AV18wallet.gxTpr_Trezordevice = StringUtil.Trim( AV9device);
         AV18wallet.gxTpr_Trezorfingerprint = AV17trezorResult.gxTpr_Fingerprint;
         AV18wallet.gxTpr_Useauthenticator = (bool)(!String.IsNullOrEmpty(StringUtil.RTrim( AV8authenticatorBase32)));
         GXt_char1 = AV10error;
         GXt_char2 = AV18wallet.gxTpr_Encryptedsecret;
         new GeneXus.Programs.distributedcrypto.argon2encryption(context ).execute(  10,  AV15newPass,  AV11extendeSecretAndAuthenticator.ToJSonString(false, true), out  GXt_char2, ref  GXt_char1) ;
         AV18wallet.gxTpr_Encryptedsecret = GXt_char2;
         AV10error = GXt_char1;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV10error)) )
         {
            new GeneXus.Programs.wallet.createwalletfiles(context ).execute(  AV18wallet) ;
         }
         else
         {
            AV10error = "There was a problem encrypting the wallet secret: " + AV10error;
         }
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
         AV10error = "";
         AV14networkTypeText = "";
         AV21walletTypeText = "";
         AV12json = "";
         AV16trezorProcessor = new GeneXus.Programs.distributedcryptographylib.SdtTrezorProcessor(context);
         AV17trezorResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV11extendeSecretAndAuthenticator = new GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator(context);
         AV18wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_char1 = "";
         GXt_char2 = "";
         /* GeneXus formulas. */
      }

      private string AV19walletName ;
      private string AV13networkType ;
      private string AV20walletType ;
      private string AV15newPass ;
      private string AV8authenticatorBase32 ;
      private string AV10error ;
      private string GXt_char1 ;
      private string GXt_char2 ;
      private string AV12json ;
      private string AV9device ;
      private string AV14networkTypeText ;
      private string AV21walletTypeText ;
      private GeneXus.Programs.distributedcryptographylib.SdtTrezorProcessor AV16trezorProcessor ;
      private GeneXus.Programs.wallet.SdtRubyResult AV17trezorResult ;
      private GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator AV11extendeSecretAndAuthenticator ;
      private GeneXus.Programs.wallet.SdtWallet AV18wallet ;
      private string aP6_error ;
   }

}
