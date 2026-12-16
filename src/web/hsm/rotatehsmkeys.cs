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
   public class rotatehsmkeys : GXProcedure
   {
      public rotatehsmkeys( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public rotatehsmkeys( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( out int aP0_newGeneration ,
                           out string aP1_error )
      {
         this.AV10newGeneration = 0 ;
         this.AV8error = "" ;
         initialize();
         ExecuteImpl();
         aP0_newGeneration=this.AV10newGeneration;
         aP1_error=this.AV8error;
      }

      public string executeUdp( out int aP0_newGeneration )
      {
         execute(out aP0_newGeneration, out aP1_error);
         return AV8error ;
      }

      public void executeSubmit( out int aP0_newGeneration ,
                                 out string aP1_error )
      {
         this.AV10newGeneration = 0 ;
         this.AV8error = "" ;
         SubmitImpl();
         aP0_newGeneration=this.AV10newGeneration;
         aP1_error=this.AV8error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV10newGeneration = 0;
         AV9HSMconfigSDT.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "hsm.dat", out  AV8error), null);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) && AV9HSMconfigSDT.gxTpr_Isactive && AV9HSMconfigSDT.gxTpr_Onruby )
         {
            GXt_SdtWallet1 = AV11wallet;
            new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
            AV11wallet = GXt_SdtWallet1;
            AV14walletTypeText = AV11wallet.gxTpr_Wallettype;
            AV13rubyResult.FromJSonString(AV12rubyProcessor.hsmrotate(StringUtil.Trim( AV11wallet.gxTpr_Rubydevice), 7000, AV14walletTypeText), null);
            if ( AV13rubyResult.gxTpr_Success )
            {
               AV10newGeneration = AV13rubyResult.gxTpr_Current;
            }
            else
            {
               AV8error = "Ruby: " + StringUtil.Trim( AV13rubyResult.gxTpr_Error);
            }
            AV9HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
            cleanup();
            if (true) return;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
         {
            if ( AV9HSMconfigSDT.gxTpr_Isactive )
            {
               if ( AV9HSMconfigSDT.gxTpr_Generation < 1 )
               {
                  AV9HSMconfigSDT.gxTpr_Generation = 1;
               }
               if ( String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV9HSMconfigSDT.gxTpr_Decryptonlygenerations))) )
               {
                  AV9HSMconfigSDT.gxTpr_Decryptonlygenerations = StringUtil.Trim( StringUtil.Str( (decimal)(AV9HSMconfigSDT.gxTpr_Generation), 10, 0));
               }
               else
               {
                  AV9HSMconfigSDT.gxTpr_Decryptonlygenerations = StringUtil.Trim( StringUtil.Str( (decimal)(AV9HSMconfigSDT.gxTpr_Generation), 10, 0))+","+StringUtil.Trim( AV9HSMconfigSDT.gxTpr_Decryptonlygenerations);
               }
               AV9HSMconfigSDT.gxTpr_Generation = (int)(AV9HSMconfigSDT.gxTpr_Generation+1);
               AV9HSMconfigSDT.gxTpr_Findresult = "";
               GXt_char2 = AV8error;
               new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  "hsm.dat",  AV9HSMconfigSDT.ToJSonString(false, true), out  GXt_char2) ;
               AV8error = GXt_char2;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
               {
                  AV10newGeneration = AV9HSMconfigSDT.gxTpr_Generation;
               }
            }
            else
            {
               AV8error = "The HSM is not active";
            }
         }
         AV9HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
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
         AV9HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
         AV11wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV14walletTypeText = "";
         AV13rubyResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV12rubyProcessor = new GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor(context);
         GXt_char2 = "";
         /* GeneXus formulas. */
      }

      private int AV10newGeneration ;
      private string AV8error ;
      private string GXt_char2 ;
      private string AV14walletTypeText ;
      private GeneXus.Programs.hsm.SdtHSMconfigSDT AV9HSMconfigSDT ;
      private GeneXus.Programs.wallet.SdtWallet AV11wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtRubyResult AV13rubyResult ;
      private GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor AV12rubyProcessor ;
      private int aP0_newGeneration ;
      private string aP1_error ;
   }

}
