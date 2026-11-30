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
   public class unlocktrezorwallet : GXProcedure
   {
      public unlocktrezorwallet( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public unlocktrezorwallet( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_password ,
                           string aP1_code ,
                           out string aP2_error )
      {
         this.AV16password = aP0_password;
         this.AV9code = aP1_code;
         this.AV11error = "" ;
         initialize();
         ExecuteImpl();
         aP2_error=this.AV11error;
      }

      public string executeUdp( string aP0_password ,
                                string aP1_code )
      {
         execute(aP0_password, aP1_code, out aP2_error);
         return AV11error ;
      }

      public void executeSubmit( string aP0_password ,
                                 string aP1_code ,
                                 out string aP2_error )
      {
         this.AV16password = aP0_password;
         this.AV9code = aP1_code;
         this.AV11error = "" ;
         SubmitImpl();
         aP2_error=this.AV11error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV11error = "";
         GXt_SdtWallet1 = AV21wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
         AV21wallet = GXt_SdtWallet1;
         GXt_char2 = AV11error;
         new GeneXus.Programs.distributedcrypto.argon2encryption(context ).execute(  20,  AV16password,  AV21wallet.gxTpr_Encryptedsecret, out  AV8clearText, ref  GXt_char2) ;
         AV11error = GXt_char2;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
         {
            cleanup();
            if (true) return;
         }
         AV12extendeSecretAndAuthenticator.FromJSonString(AV8clearText, null);
         AV8clearText = "";
         AV21wallet.gxTpr_Networktype = AV12extendeSecretAndAuthenticator.gxTpr_Networktype;
         new GeneXus.Programs.wallet.setwallet(context ).execute(  AV21wallet) ;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV12extendeSecretAndAuthenticator.gxTpr_Authenticatorbase32)) )
         {
            AV13isValid = AV20TwoFactorAuthenticator.validatetwofactorpin(StringUtil.Trim( AV12extendeSecretAndAuthenticator.gxTpr_Authenticatorbase32), StringUtil.Trim( AV9code), true);
            if ( ! AV13isValid )
            {
               AV11error = "Error validating Authenticator";
               cleanup();
               if (true) return;
            }
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV21wallet.gxTpr_Trezordevice)) )
         {
            AV11error = "This Trezor wallet has no Trezor device";
            cleanup();
            if (true) return;
         }
         AV10device = StringUtil.Trim( AV21wallet.gxTpr_Trezordevice);
         AV15networkTypeText = AV21wallet.gxTpr_Networktype;
         AV22walletTypeText = AV21wallet.gxTpr_Wallettype;
         AV14json = AV18trezorProcessor.getpublicinfo(AV10device, AV15networkTypeText, AV22walletTypeText);
         AV19trezorPublic.FromJSonString(AV14json, null);
         if ( ! AV19trezorPublic.gxTpr_Success )
         {
            AV11error = "Trezor: " + StringUtil.Trim( AV19trezorPublic.gxTpr_Error);
            cleanup();
            if (true) return;
         }
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV21wallet.gxTpr_Trezorfingerprint)) && ( StringUtil.StrCmp(StringUtil.Trim( AV21wallet.gxTpr_Trezorfingerprint), StringUtil.Trim( AV19trezorPublic.gxTpr_Fingerprint)) != 0 ) )
         {
            AV11error = "This Trezor holds another wallet (fingerprint " + StringUtil.Trim( AV19trezorPublic.gxTpr_Fingerprint) + ", expected " + StringUtil.Trim( AV21wallet.gxTpr_Trezorfingerprint) + ")";
            cleanup();
            if (true) return;
         }
         AV14json = AV18trezorProcessor.getutilitykeys(AV10device, AV15networkTypeText, AV22walletTypeText);
         AV17trezorKeys.FromJSonString(AV14json, null);
         AV14json = "";
         if ( ! AV17trezorKeys.gxTpr_Success )
         {
            AV11error = "Trezor: " + StringUtil.Trim( AV17trezorKeys.gxTpr_Error);
            cleanup();
            if (true) return;
         }
         GXt_char2 = AV11error;
         new GeneXus.Programs.wallet.rubysetsessionkeys(context ).execute(  AV19trezorPublic,  AV17trezorKeys, out  GXt_char2) ;
         AV11error = GXt_char2;
         AV17trezorKeys = new GeneXus.Programs.wallet.SdtRubyResult(context);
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
         AV11error = "";
         AV21wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV8clearText = "";
         AV12extendeSecretAndAuthenticator = new GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator(context);
         AV20TwoFactorAuthenticator = new GeneXus.Programs.googleauthenticator.SdtTwoFactorAuthenticator(context);
         AV10device = "";
         AV15networkTypeText = "";
         AV22walletTypeText = "";
         AV14json = "";
         AV18trezorProcessor = new GeneXus.Programs.distributedcryptographylib.SdtTrezorProcessor(context);
         AV19trezorPublic = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV17trezorKeys = new GeneXus.Programs.wallet.SdtRubyResult(context);
         GXt_char2 = "";
         /* GeneXus formulas. */
      }

      private string AV16password ;
      private string AV9code ;
      private string GXt_char2 ;
      private bool AV13isValid ;
      private string AV8clearText ;
      private string AV14json ;
      private string AV11error ;
      private string AV10device ;
      private string AV15networkTypeText ;
      private string AV22walletTypeText ;
      private GeneXus.Programs.wallet.SdtWallet AV21wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator AV12extendeSecretAndAuthenticator ;
      private GeneXus.Programs.googleauthenticator.SdtTwoFactorAuthenticator AV20TwoFactorAuthenticator ;
      private GeneXus.Programs.distributedcryptographylib.SdtTrezorProcessor AV18trezorProcessor ;
      private GeneXus.Programs.wallet.SdtRubyResult AV19trezorPublic ;
      private GeneXus.Programs.wallet.SdtRubyResult AV17trezorKeys ;
      private string aP2_error ;
   }

}
