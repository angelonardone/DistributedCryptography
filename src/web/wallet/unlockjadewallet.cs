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
   public class unlockjadewallet : GXProcedure
   {
      public unlockjadewallet( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public unlockjadewallet( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_password ,
                           string aP1_code ,
                           out string aP2_error )
      {
         this.AV21password = aP0_password;
         this.AV10code = aP1_code;
         this.AV12error = "" ;
         initialize();
         ExecuteImpl();
         aP2_error=this.AV12error;
      }

      public string executeUdp( string aP0_password ,
                                string aP1_code )
      {
         execute(aP0_password, aP1_code, out aP2_error);
         return AV12error ;
      }

      public void executeSubmit( string aP0_password ,
                                 string aP1_code ,
                                 out string aP2_error )
      {
         this.AV21password = aP0_password;
         this.AV10code = aP1_code;
         this.AV12error = "" ;
         SubmitImpl();
         aP2_error=this.AV12error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV12error = "";
         GXt_SdtWallet1 = AV23wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
         AV23wallet = GXt_SdtWallet1;
         GXt_char2 = AV12error;
         new GeneXus.Programs.distributedcrypto.argon2encryption(context ).execute(  20,  AV21password,  AV23wallet.gxTpr_Encryptedsecret, out  AV9clearText, ref  GXt_char2) ;
         AV12error = GXt_char2;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV12error)) )
         {
            cleanup();
            if (true) return;
         }
         AV13extendeSecretAndAuthenticator.FromJSonString(AV9clearText, null);
         AV9clearText = "";
         AV23wallet.gxTpr_Networktype = AV13extendeSecretAndAuthenticator.gxTpr_Networktype;
         new GeneXus.Programs.wallet.setwallet(context ).execute(  AV23wallet) ;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV13extendeSecretAndAuthenticator.gxTpr_Authenticatorbase32)) )
         {
            AV14isValid = AV22TwoFactorAuthenticator.validatetwofactorpin(StringUtil.Trim( AV13extendeSecretAndAuthenticator.gxTpr_Authenticatorbase32), StringUtil.Trim( AV10code), true);
            if ( ! AV14isValid )
            {
               AV12error = "Error validating Authenticator";
               cleanup();
               if (true) return;
            }
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV23wallet.gxTpr_Jadedevice)) || String.IsNullOrEmpty(StringUtil.RTrim( AV13extendeSecretAndAuthenticator.gxTpr_Jadeutilitywords)) )
         {
            AV12error = "This Jade wallet has no Jade device or no utility words";
            cleanup();
            if (true) return;
         }
         AV11device = StringUtil.Trim( AV23wallet.gxTpr_Jadedevice);
         AV20networkTypeText = AV23wallet.gxTpr_Networktype;
         AV24walletTypeText = AV23wallet.gxTpr_Wallettype;
         AV19json = AV16jadeProcessor.unlock(AV11device, AV20networkTypeText, StringUtil.Trim( AV23wallet.gxTpr_Jadeoraclemode), StringUtil.Trim( AV13extendeSecretAndAuthenticator.gxTpr_Oraclekey), AV23wallet.gxTpr_Encryptedoracle);
         AV13extendeSecretAndAuthenticator.gxTpr_Oraclekey = "";
         AV18jadeResult.FromJSonString(AV19json, null);
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV18jadeResult.gxTpr_Encryptedoracle)) )
         {
            AV23wallet.gxTpr_Encryptedoracle = AV18jadeResult.gxTpr_Encryptedoracle;
            new GeneXus.Programs.wallet.setwallet(context ).execute(  AV23wallet) ;
            GXt_char2 = AV8auxError;
            new GeneXus.Programs.wallet.saverubyoracle(context ).execute(  AV23wallet.gxTpr_Walletfilename,  AV18jadeResult.gxTpr_Encryptedoracle, out  GXt_char2) ;
            AV8auxError = GXt_char2;
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV8auxError)) )
            {
               AV12error = "The oracle state could not be saved: " + StringUtil.Trim( AV8auxError);
               cleanup();
               if (true) return;
            }
         }
         if ( ! AV18jadeResult.gxTpr_Success )
         {
            AV12error = "Jade: " + StringUtil.Trim( AV18jadeResult.gxTpr_Error);
            cleanup();
            if (true) return;
         }
         if ( ! AV18jadeResult.gxTpr_Unlocked )
         {
            AV12error = "Wrong PIN on the Jade. After 3 wrong PINs the Jade erases its wallet; it can be restored from the words";
            cleanup();
            if (true) return;
         }
         AV19json = AV16jadeProcessor.getpublicinfo(AV11device, AV20networkTypeText, AV24walletTypeText);
         AV17jadePublic.FromJSonString(AV19json, null);
         if ( ! AV17jadePublic.gxTpr_Success )
         {
            AV12error = "Jade: " + StringUtil.Trim( AV17jadePublic.gxTpr_Error);
            cleanup();
            if (true) return;
         }
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV23wallet.gxTpr_Jadefingerprint)) && ( StringUtil.StrCmp(StringUtil.Trim( AV23wallet.gxTpr_Jadefingerprint), StringUtil.Trim( AV17jadePublic.gxTpr_Fingerprint)) != 0 ) )
         {
            AV12error = "This Jade holds another wallet (fingerprint " + StringUtil.Trim( AV17jadePublic.gxTpr_Fingerprint) + ", expected " + StringUtil.Trim( AV23wallet.gxTpr_Jadefingerprint) + ")";
            cleanup();
            if (true) return;
         }
         AV19json = AV16jadeProcessor.utilitykeys(StringUtil.Trim( AV13extendeSecretAndAuthenticator.gxTpr_Jadeutilitywords), AV20networkTypeText, AV24walletTypeText);
         AV13extendeSecretAndAuthenticator = new GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator(context);
         AV15jadeKeys.FromJSonString(AV19json, null);
         AV19json = "";
         if ( ! AV15jadeKeys.gxTpr_Success )
         {
            AV12error = "Jade: " + StringUtil.Trim( AV15jadeKeys.gxTpr_Error);
            cleanup();
            if (true) return;
         }
         GXt_char2 = AV12error;
         new GeneXus.Programs.wallet.rubysetsessionkeys(context ).execute(  AV17jadePublic,  AV15jadeKeys, out  GXt_char2) ;
         AV12error = GXt_char2;
         AV15jadeKeys = new GeneXus.Programs.wallet.SdtRubyResult(context);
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
         AV12error = "";
         AV23wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV9clearText = "";
         AV13extendeSecretAndAuthenticator = new GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator(context);
         AV22TwoFactorAuthenticator = new GeneXus.Programs.googleauthenticator.SdtTwoFactorAuthenticator(context);
         AV11device = "";
         AV20networkTypeText = "";
         AV24walletTypeText = "";
         AV19json = "";
         AV16jadeProcessor = new GeneXus.Programs.distributedcryptographylib.SdtJadeProcessor(context);
         AV18jadeResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV8auxError = "";
         AV17jadePublic = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV15jadeKeys = new GeneXus.Programs.wallet.SdtRubyResult(context);
         GXt_char2 = "";
         /* GeneXus formulas. */
      }

      private string AV21password ;
      private string AV10code ;
      private string GXt_char2 ;
      private bool AV14isValid ;
      private string AV9clearText ;
      private string AV19json ;
      private string AV12error ;
      private string AV11device ;
      private string AV20networkTypeText ;
      private string AV24walletTypeText ;
      private string AV8auxError ;
      private GeneXus.Programs.wallet.SdtWallet AV23wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator AV13extendeSecretAndAuthenticator ;
      private GeneXus.Programs.googleauthenticator.SdtTwoFactorAuthenticator AV22TwoFactorAuthenticator ;
      private GeneXus.Programs.distributedcryptographylib.SdtJadeProcessor AV16jadeProcessor ;
      private GeneXus.Programs.wallet.SdtRubyResult AV18jadeResult ;
      private GeneXus.Programs.wallet.SdtRubyResult AV17jadePublic ;
      private GeneXus.Programs.wallet.SdtRubyResult AV15jadeKeys ;
      private string aP2_error ;
   }

}
