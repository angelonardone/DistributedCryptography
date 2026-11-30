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
   public class createjadewallet : GXProcedure
   {
      public createjadewallet( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public createjadewallet( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_walletName ,
                           string aP1_networkType ,
                           string aP2_walletType ,
                           string aP3_device ,
                           string aP4_oracleMode ,
                           string aP5_newPass ,
                           string aP6_authenticatorBase32 ,
                           out string aP7_error )
      {
         this.AV25walletName = aP0_walletName;
         this.AV17networkType = aP1_networkType;
         this.AV26walletType = aP2_walletType;
         this.AV9device = aP3_device;
         this.AV21oracleMode = aP4_oracleMode;
         this.AV19newPass = aP5_newPass;
         this.AV8authenticatorBase32 = aP6_authenticatorBase32;
         this.AV11error = "" ;
         initialize();
         ExecuteImpl();
         aP7_error=this.AV11error;
      }

      public string executeUdp( string aP0_walletName ,
                                string aP1_networkType ,
                                string aP2_walletType ,
                                string aP3_device ,
                                string aP4_oracleMode ,
                                string aP5_newPass ,
                                string aP6_authenticatorBase32 )
      {
         execute(aP0_walletName, aP1_networkType, aP2_walletType, aP3_device, aP4_oracleMode, aP5_newPass, aP6_authenticatorBase32, out aP7_error);
         return AV11error ;
      }

      public void executeSubmit( string aP0_walletName ,
                                 string aP1_networkType ,
                                 string aP2_walletType ,
                                 string aP3_device ,
                                 string aP4_oracleMode ,
                                 string aP5_newPass ,
                                 string aP6_authenticatorBase32 ,
                                 out string aP7_error )
      {
         this.AV25walletName = aP0_walletName;
         this.AV17networkType = aP1_networkType;
         this.AV26walletType = aP2_walletType;
         this.AV9device = aP3_device;
         this.AV21oracleMode = aP4_oracleMode;
         this.AV19newPass = aP5_newPass;
         this.AV8authenticatorBase32 = aP6_authenticatorBase32;
         this.AV11error = "" ;
         SubmitImpl();
         aP7_error=this.AV11error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_char1 = AV11error;
         new GeneXus.Programs.wallet.checkwalletcreation(context ).execute(  AV25walletName, out  GXt_char1) ;
         AV11error = GXt_char1;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
         {
            cleanup();
            if (true) return;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV9device)) )
         {
            AV11error = "Choose the Jade (press Find Jade)";
            cleanup();
            if (true) return;
         }
         if ( ( StringUtil.StrCmp(AV26walletType, "BIP44") != 0 ) && ( StringUtil.StrCmp(AV26walletType, "BIP49") != 0 ) && ( StringUtil.StrCmp(AV26walletType, "BIP84") != 0 ) && ( StringUtil.StrCmp(AV26walletType, "BIP86") != 0 ) )
         {
            AV11error = "Choose the type of the wallet: BIP44, BIP49, BIP84 or BIP86";
            cleanup();
            if (true) return;
         }
         if ( ( StringUtil.StrCmp(StringUtil.Trim( AV21oracleMode), "blockstream") != 0 ) && ( StringUtil.StrCmp(StringUtil.Trim( AV21oracleMode), "wallet") != 0 ) )
         {
            AV11error = "Choose the PIN oracle of the Jade";
            cleanup();
            if (true) return;
         }
         AV18networkTypeText = AV17networkType;
         AV27walletTypeText = AV26walletType;
         AV20oracleKey = "";
         AV10encryptedOracle = "";
         if ( StringUtil.StrCmp(StringUtil.Trim( AV21oracleMode), "wallet") == 0 )
         {
            AV22rubyOracle.FromJSonString(AV23rubyProcessor.createoracle(), null);
            AV20oracleKey = AV22rubyOracle.gxTpr_Oraclekey;
            AV10encryptedOracle = AV22rubyOracle.gxTpr_Encryptedoracle;
            AV15jadeResult.FromJSonString(AV14jadeProcessor.pairwalletoracle(StringUtil.Trim( AV9device), AV20oracleKey, AV10encryptedOracle), null);
            if ( ! AV15jadeResult.gxTpr_Success )
            {
               AV11error = "Jade: " + StringUtil.Trim( AV15jadeResult.gxTpr_Error);
               cleanup();
               if (true) return;
            }
         }
         AV15jadeResult.FromJSonString(AV14jadeProcessor.unlock(StringUtil.Trim( AV9device), AV18networkTypeText, StringUtil.Trim( AV21oracleMode), AV20oracleKey, AV10encryptedOracle), null);
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV15jadeResult.gxTpr_Encryptedoracle)) )
         {
            AV10encryptedOracle = AV15jadeResult.gxTpr_Encryptedoracle;
         }
         if ( ! AV15jadeResult.gxTpr_Success )
         {
            AV11error = "Jade: " + StringUtil.Trim( AV15jadeResult.gxTpr_Error);
            cleanup();
            if (true) return;
         }
         if ( ! AV15jadeResult.gxTpr_Unlocked )
         {
            AV11error = "The Jade did not accept the PIN";
            cleanup();
            if (true) return;
         }
         AV15jadeResult.FromJSonString(AV14jadeProcessor.getpublicinfo(StringUtil.Trim( AV9device), AV18networkTypeText, AV27walletTypeText), null);
         if ( ! AV15jadeResult.gxTpr_Success )
         {
            AV11error = "Jade: " + StringUtil.Trim( AV15jadeResult.gxTpr_Error);
            cleanup();
            if (true) return;
         }
         AV13fingerprint = AV15jadeResult.gxTpr_Fingerprint;
         AV16jadeWords.FromJSonString(AV14jadeProcessor.getutilitywords(StringUtil.Trim( AV9device)), null);
         if ( ! AV16jadeWords.gxTpr_Success )
         {
            AV11error = "Jade: " + StringUtil.Trim( AV16jadeWords.gxTpr_Error);
            if ( AV16jadeWords.gxTpr_Cancelled )
            {
               AV11error = "The key export was declined on the Jade: the wallet needs it once, for its utility keys (login, chat, files)";
            }
            cleanup();
            if (true) return;
         }
         AV12extendeSecretAndAuthenticator.gxTpr_Networktype = AV17networkType;
         AV12extendeSecretAndAuthenticator.gxTpr_Authenticatorbase32 = StringUtil.Trim( AV8authenticatorBase32);
         AV12extendeSecretAndAuthenticator.gxTpr_Oraclekey = AV20oracleKey;
         AV12extendeSecretAndAuthenticator.gxTpr_Jadeutilitywords = AV16jadeWords.gxTpr_Utilitywords;
         AV16jadeWords = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV24wallet.gxTpr_Walletname = AV25walletName;
         AV24wallet.gxTpr_Networktype = AV17networkType;
         AV24wallet.gxTpr_Wallettype = AV26walletType;
         AV24wallet.gxTpr_Keystorage = "Jade";
         AV24wallet.gxTpr_Jadedevice = StringUtil.Trim( AV9device);
         AV24wallet.gxTpr_Jadefingerprint = AV13fingerprint;
         AV24wallet.gxTpr_Jadeoraclemode = StringUtil.Trim( AV21oracleMode);
         AV24wallet.gxTpr_Encryptedoracle = AV10encryptedOracle;
         AV24wallet.gxTpr_Useauthenticator = (bool)(!String.IsNullOrEmpty(StringUtil.RTrim( AV8authenticatorBase32)));
         GXt_char1 = AV11error;
         GXt_char2 = AV24wallet.gxTpr_Encryptedsecret;
         new GeneXus.Programs.distributedcrypto.argon2encryption(context ).execute(  10,  AV19newPass,  AV12extendeSecretAndAuthenticator.ToJSonString(false, true), out  GXt_char2, ref  GXt_char1) ;
         AV24wallet.gxTpr_Encryptedsecret = GXt_char2;
         AV11error = GXt_char1;
         AV12extendeSecretAndAuthenticator = new GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator(context);
         AV20oracleKey = "";
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
         {
            new GeneXus.Programs.wallet.createwalletfiles(context ).execute(  AV24wallet) ;
         }
         else
         {
            AV11error = "There was a problem encrypting the wallet secret: " + AV11error;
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
         AV11error = "";
         AV18networkTypeText = "";
         AV27walletTypeText = "";
         AV20oracleKey = "";
         AV10encryptedOracle = "";
         AV22rubyOracle = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV23rubyProcessor = new GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor(context);
         AV15jadeResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV14jadeProcessor = new GeneXus.Programs.distributedcryptographylib.SdtJadeProcessor(context);
         AV13fingerprint = "";
         AV16jadeWords = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV12extendeSecretAndAuthenticator = new GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator(context);
         AV24wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_char1 = "";
         GXt_char2 = "";
         /* GeneXus formulas. */
      }

      private string AV25walletName ;
      private string AV17networkType ;
      private string AV26walletType ;
      private string AV21oracleMode ;
      private string AV19newPass ;
      private string AV8authenticatorBase32 ;
      private string AV11error ;
      private string AV20oracleKey ;
      private string AV13fingerprint ;
      private string GXt_char1 ;
      private string GXt_char2 ;
      private string AV10encryptedOracle ;
      private string AV9device ;
      private string AV18networkTypeText ;
      private string AV27walletTypeText ;
      private GeneXus.Programs.wallet.SdtRubyResult AV22rubyOracle ;
      private GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor AV23rubyProcessor ;
      private GeneXus.Programs.wallet.SdtRubyResult AV15jadeResult ;
      private GeneXus.Programs.distributedcryptographylib.SdtJadeProcessor AV14jadeProcessor ;
      private GeneXus.Programs.wallet.SdtRubyResult AV16jadeWords ;
      private GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator AV12extendeSecretAndAuthenticator ;
      private GeneXus.Programs.wallet.SdtWallet AV24wallet ;
      private string aP7_error ;
   }

}
