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
namespace GeneXus.Programs.hsm {
   public class sethsmgeneration : GXProcedure
   {
      public sethsmgeneration( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public sethsmgeneration( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( int aP0_generation ,
                           int aP1_findIndex ,
                           string aP2_findPubKey ,
                           out string aP3_error )
      {
         this.AV11generation = aP0_generation;
         this.AV9findIndex = aP1_findIndex;
         this.AV10findPubKey = aP2_findPubKey;
         this.AV8error = "" ;
         initialize();
         ExecuteImpl();
         aP3_error=this.AV8error;
      }

      public string executeUdp( int aP0_generation ,
                                int aP1_findIndex ,
                                string aP2_findPubKey )
      {
         execute(aP0_generation, aP1_findIndex, aP2_findPubKey, out aP3_error);
         return AV8error ;
      }

      public void executeSubmit( int aP0_generation ,
                                 int aP1_findIndex ,
                                 string aP2_findPubKey ,
                                 out string aP3_error )
      {
         this.AV11generation = aP0_generation;
         this.AV9findIndex = aP1_findIndex;
         this.AV10findPubKey = aP2_findPubKey;
         this.AV8error = "" ;
         SubmitImpl();
         aP3_error=this.AV8error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV12HSMconfigSDT.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "hsm.dat", out  AV8error), null);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) && AV12HSMconfigSDT.gxTpr_Isactive && AV12HSMconfigSDT.gxTpr_Onruby )
         {
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV10findPubKey))) )
            {
               AV8error = "For the HSM on Ruby write the generation number (Find my generation works only for the HSM in memory)";
            }
            else
            {
               if ( ( AV11generation < 1 ) || ( AV11generation > 1000000 ) )
               {
                  AV8error = "The generation must be a number from 1 to 1000000";
               }
               else
               {
                  GXt_SdtWallet1 = AV13wallet;
                  new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
                  AV13wallet = GXt_SdtWallet1;
                  AV16walletTypeText = AV13wallet.gxTpr_Wallettype;
                  AV15rubyResult.FromJSonString(AV14rubyProcessor.hsmsetgeneration(StringUtil.Trim( AV13wallet.gxTpr_Rubydevice), 7000, AV11generation, "", AV16walletTypeText), null);
                  if ( ! AV15rubyResult.gxTpr_Success )
                  {
                     AV8error = "Ruby: " + StringUtil.Trim( AV15rubyResult.gxTpr_Error);
                  }
               }
            }
            AV12HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
            cleanup();
            if (true) return;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
         {
            if ( ! AV12HSMconfigSDT.gxTpr_Isactive )
            {
               AV8error = "The HSM is not active";
            }
            else
            {
               if ( ( AV12HSMconfigSDT.gxTpr_Generation > 1 ) || ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV12HSMconfigSDT.gxTpr_Decryptonlygenerations))) )
               {
                  AV8error = "The keys of this HSM have already been rotated: the generation can be set only on a restored wallet, before any rotation";
               }
               else
               {
                  if ( String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV10findPubKey))) )
                  {
                     if ( ( AV11generation < 1 ) || ( AV11generation > 1000000 ) )
                     {
                        AV8error = "The generation must be a number from 1 to 1000000";
                     }
                     else
                     {
                        AV12HSMconfigSDT.gxTpr_Generation = AV11generation;
                        AV12HSMconfigSDT.gxTpr_Findresult = "Generation "+StringUtil.Trim( StringUtil.Str( (decimal)(AV11generation), 10, 0))+" set by hand: open the wallet again to start it.";
                     }
                  }
                  else
                  {
                     if ( AV9findIndex < 0 )
                     {
                        AV8error = "The index must be 0 or more";
                     }
                     else
                     {
                        AV12HSMconfigSDT.gxTpr_Findpubkey = StringUtil.Trim( AV10findPubKey);
                        AV12HSMconfigSDT.gxTpr_Findindex = AV9findIndex;
                        AV12HSMconfigSDT.gxTpr_Findresult = "";
                     }
                  }
                  if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
                  {
                     GXt_char2 = AV8error;
                     new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  "hsm.dat",  AV12HSMconfigSDT.ToJSonString(false, true), out  GXt_char2) ;
                     AV8error = GXt_char2;
                  }
               }
            }
         }
         AV12HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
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
         AV8error = "";
         AV12HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
         AV13wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV16walletTypeText = "";
         AV15rubyResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV14rubyProcessor = new GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor(context);
         GXt_char2 = "";
         /* GeneXus formulas. */
      }

      private int AV11generation ;
      private int AV9findIndex ;
      private string AV10findPubKey ;
      private string AV8error ;
      private string GXt_char2 ;
      private string AV16walletTypeText ;
      private GeneXus.Programs.hsm.SdtHSMconfigSDT AV12HSMconfigSDT ;
      private GeneXus.Programs.wallet.SdtWallet AV13wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtRubyResult AV15rubyResult ;
      private GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor AV14rubyProcessor ;
      private string aP3_error ;
   }

}
