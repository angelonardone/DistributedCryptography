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
   public class replacerubydevice : GXProcedure
   {
      public replacerubydevice( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public replacerubydevice( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_walletName ,
                           string aP1_password ,
                           string aP2_code ,
                           string aP3_device ,
                           out string aP4_error ,
                           out string aP5_message )
      {
         this.AV26walletName = aP0_walletName;
         this.AV18password = aP1_password;
         this.AV9code = aP2_code;
         this.AV10device = aP3_device;
         this.AV11error = "" ;
         this.AV16message = "" ;
         initialize();
         ExecuteImpl();
         aP4_error=this.AV11error;
         aP5_message=this.AV16message;
      }

      public string executeUdp( string aP0_walletName ,
                                string aP1_password ,
                                string aP2_code ,
                                string aP3_device ,
                                out string aP4_error )
      {
         execute(aP0_walletName, aP1_password, aP2_code, aP3_device, out aP4_error, out aP5_message);
         return AV16message ;
      }

      public void executeSubmit( string aP0_walletName ,
                                 string aP1_password ,
                                 string aP2_code ,
                                 string aP3_device ,
                                 out string aP4_error ,
                                 out string aP5_message )
      {
         this.AV26walletName = aP0_walletName;
         this.AV18password = aP1_password;
         this.AV9code = aP2_code;
         this.AV10device = aP3_device;
         this.AV11error = "" ;
         this.AV16message = "" ;
         SubmitImpl();
         aP4_error=this.AV11error;
         aP5_message=this.AV16message;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV11error = "";
         AV16message = "";
         if ( ! new GeneXus.Programs.wallet.islocalrequest(context).executeUdp( ) )
         {
            AV11error = "Ruby can be replaced only on the computer where the application runs";
            cleanup();
            if (true) return;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV10device))) )
         {
            AV11error = "Choose the Ruby device";
            cleanup();
            if (true) return;
         }
         AV13found = false;
         GXt_objcol_SdtWallet1 = AV27wallets;
         new GeneXus.Programs.wallet.readallwallets(context ).execute( out  GXt_objcol_SdtWallet1) ;
         AV27wallets = GXt_objcol_SdtWallet1;
         AV28GXV1 = 1;
         while ( AV28GXV1 <= AV27wallets.Count )
         {
            AV25walletItem = ((GeneXus.Programs.wallet.SdtWallet)AV27wallets.Item(AV28GXV1));
            if ( StringUtil.StrCmp(StringUtil.Trim( AV25walletItem.gxTpr_Walletname), StringUtil.Trim( AV26walletName)) == 0 )
            {
               AV22wallet = AV25walletItem;
               AV13found = true;
            }
            AV28GXV1 = (int)(AV28GXV1+1);
         }
         if ( ! AV13found )
         {
            AV11error = "The wallet was not found";
            cleanup();
            if (true) return;
         }
         if ( StringUtil.StrCmp(AV22wallet.gxTpr_Keystorage, "Ruby") != 0 )
         {
            AV11error = "This is not a Ruby wallet";
            cleanup();
            if (true) return;
         }
         GXt_char2 = AV11error;
         new GeneXus.Programs.distributedcrypto.argon2encryption(context ).execute(  20,  AV18password,  AV22wallet.gxTpr_Encryptedsecret, out  AV8clearText, ref  GXt_char2) ;
         AV11error = GXt_char2;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
         {
            AV11error = "Wrong password";
            cleanup();
            if (true) return;
         }
         AV12extendeSecretAndAuthenticator.FromJSonString(AV8clearText, null);
         AV8clearText = "";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV12extendeSecretAndAuthenticator.gxTpr_Authenticatorbase32)) )
         {
            AV14isValid = AV21TwoFactorAuthenticator.validatetwofactorpin(StringUtil.Trim( AV12extendeSecretAndAuthenticator.gxTpr_Authenticatorbase32), StringUtil.Trim( AV9code), true);
            if ( ! AV14isValid )
            {
               AV12extendeSecretAndAuthenticator = new GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator(context);
               AV11error = "Error validating Authenticator";
               cleanup();
               if (true) return;
            }
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV12extendeSecretAndAuthenticator.gxTpr_Oraclekey)) || String.IsNullOrEmpty(StringUtil.RTrim( AV22wallet.gxTpr_Rubyfingerprint)) )
         {
            AV12extendeSecretAndAuthenticator = new GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator(context);
            AV11error = "This Ruby wallet has no oracle or no Ruby fingerprint";
            cleanup();
            if (true) return;
         }
         AV17networkTypeText = AV12extendeSecretAndAuthenticator.gxTpr_Networktype;
         AV15json = AV19rubyProcessor.replacedevice(StringUtil.Trim( AV10device), AV17networkTypeText, StringUtil.Trim( AV12extendeSecretAndAuthenticator.gxTpr_Oraclekey), AV22wallet.gxTpr_Encryptedoracle, StringUtil.Trim( AV22wallet.gxTpr_Rubyfingerprint));
         AV12extendeSecretAndAuthenticator = new GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator(context);
         AV20rubyResult.FromJSonString(AV15json, null);
         AV15json = "";
         if ( ! AV20rubyResult.gxTpr_Success )
         {
            AV11error = "Ruby: " + StringUtil.Trim( AV20rubyResult.gxTpr_Error);
            cleanup();
            if (true) return;
         }
         AV24walletFileName = AV22wallet.gxTpr_Walletfilename;
         GXt_SdtWallet3 = AV22wallet;
         new GeneXus.Programs.wallet.readwallet(context ).execute(  AV24walletFileName, out  GXt_SdtWallet3) ;
         AV22wallet = GXt_SdtWallet3;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV22wallet.gxTpr_Walletfilename)) )
         {
            AV11error = "The wallet file could not be read";
            cleanup();
            if (true) return;
         }
         AV22wallet.gxTpr_Encryptedoracle = AV20rubyResult.gxTpr_Encryptedoracle;
         AV22wallet.gxTpr_Rubydevice = StringUtil.Trim( AV10device);
         AV23walletFile.Source = StringUtil.Trim( AV22wallet.gxTpr_Walletfilename);
         AV23walletFile.WriteAllText(AV22wallet.ToJSonString(false, true), "");
         AV16message = StringUtil.Format( "Ruby replaced: the wallet %1 (fingerprint %2) now opens with this Ruby and its new PIN. The old Ruby can no longer open it.", StringUtil.Trim( AV26walletName), StringUtil.Trim( AV20rubyResult.gxTpr_Fingerprint), "", "", "", "", "", "", "");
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
         AV16message = "";
         AV27wallets = new GXBaseCollection<GeneXus.Programs.wallet.SdtWallet>( context, "Wallet", "distributedcryptography");
         GXt_objcol_SdtWallet1 = new GXBaseCollection<GeneXus.Programs.wallet.SdtWallet>( context, "Wallet", "distributedcryptography");
         AV25walletItem = new GeneXus.Programs.wallet.SdtWallet(context);
         AV22wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_char2 = "";
         AV8clearText = "";
         AV12extendeSecretAndAuthenticator = new GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator(context);
         AV21TwoFactorAuthenticator = new GeneXus.Programs.googleauthenticator.SdtTwoFactorAuthenticator(context);
         AV17networkTypeText = "";
         AV15json = "";
         AV19rubyProcessor = new GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor(context);
         AV20rubyResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV24walletFileName = "";
         GXt_SdtWallet3 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV23walletFile = new GxFile(context.GetPhysicalPath());
         /* GeneXus formulas. */
      }

      private int AV28GXV1 ;
      private string AV26walletName ;
      private string AV18password ;
      private string AV9code ;
      private string GXt_char2 ;
      private bool AV13found ;
      private bool AV14isValid ;
      private string AV8clearText ;
      private string AV15json ;
      private string AV10device ;
      private string AV11error ;
      private string AV16message ;
      private string AV17networkTypeText ;
      private string AV24walletFileName ;
      private GxFile AV23walletFile ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtWallet> AV27wallets ;
      private GXBaseCollection<GeneXus.Programs.wallet.SdtWallet> GXt_objcol_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtWallet AV25walletItem ;
      private GeneXus.Programs.wallet.SdtWallet AV22wallet ;
      private GeneXus.Programs.wallet.SdtExtendeSecretAndAuthenticator AV12extendeSecretAndAuthenticator ;
      private GeneXus.Programs.googleauthenticator.SdtTwoFactorAuthenticator AV21TwoFactorAuthenticator ;
      private GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor AV19rubyProcessor ;
      private GeneXus.Programs.wallet.SdtRubyResult AV20rubyResult ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet3 ;
      private string aP4_error ;
      private string aP5_message ;
   }

}
