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
   public class finishhsmrotation : GXProcedure
   {
      public finishhsmrotation( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public finishhsmrotation( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( int aP0_generation ,
                           out string aP1_error )
      {
         this.AV10generation = aP0_generation;
         this.AV8error = "" ;
         initialize();
         ExecuteImpl();
         aP1_error=this.AV8error;
      }

      public string executeUdp( int aP0_generation )
      {
         execute(aP0_generation, out aP1_error);
         return AV8error ;
      }

      public void executeSubmit( int aP0_generation ,
                                 out string aP1_error )
      {
         this.AV10generation = aP0_generation;
         this.AV8error = "" ;
         SubmitImpl();
         aP1_error=this.AV8error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV11HSMconfigSDT.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "hsm.dat", out  AV8error), null);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) && AV11HSMconfigSDT.gxTpr_Isactive && AV11HSMconfigSDT.gxTpr_Onruby )
         {
            GXt_SdtWallet1 = AV18wallet;
            new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
            AV18wallet = GXt_SdtWallet1;
            AV21walletTypeText = AV18wallet.gxTpr_Wallettype;
            AV20rubyResult.FromJSonString(AV19rubyProcessor.hsmfinish(StringUtil.Trim( AV18wallet.gxTpr_Rubydevice), 7000, AV10generation, AV21walletTypeText), null);
            if ( ! AV20rubyResult.gxTpr_Success )
            {
               AV8error = "Ruby: " + StringUtil.Trim( AV20rubyResult.gxTpr_Error);
            }
            AV11HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
            cleanup();
            if (true) return;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
         {
            AV9found = false;
            AV17remaining = "";
            AV16parts = GxRegex.Split(AV11HSMconfigSDT.gxTpr_Decryptonlygenerations,",");
            AV22GXV1 = 1;
            while ( AV22GXV1 <= AV16parts.Count )
            {
               AV15part = AV16parts.GetString(AV22GXV1);
               if ( ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV15part))) )
               {
                  if ( ( NumberUtil.Val( AV15part, ".") == Convert.ToDecimal( AV10generation )) )
                  {
                     AV9found = true;
                  }
                  else
                  {
                     if ( String.IsNullOrEmpty(StringUtil.RTrim( AV17remaining)) )
                     {
                        AV17remaining = StringUtil.Trim( AV15part);
                     }
                     else
                     {
                        AV17remaining = StringUtil.Trim( AV17remaining) + "," + StringUtil.Trim( AV15part);
                     }
                  }
               }
               AV22GXV1 = (int)(AV22GXV1+1);
            }
            if ( ! AV9found )
            {
               AV8error = "Generation " + StringUtil.Trim( StringUtil.Str( (decimal)(AV10generation), 10, 0)) + " is not waiting to be finished";
            }
            else
            {
               AV13isMine = AV12HsmManager.isrunningwithapikey(AV11HSMconfigSDT.gxTpr_Apikey);
               if ( AV13isMine && ( AV12HsmManager.getcurrentgeneration() == AV10generation ) )
               {
                  AV8error = "The running HSM still uses generation " + StringUtil.Trim( StringUtil.Str( (decimal)(AV10generation), 10, 0)) + ": open the wallet again first, to start generation " + StringUtil.Trim( StringUtil.Str( (decimal)(AV11HSMconfigSDT.gxTpr_Generation), 10, 0));
               }
               else
               {
                  AV11HSMconfigSDT.gxTpr_Decryptonlygenerations = AV17remaining;
                  GXt_char2 = AV8error;
                  new GeneXus.Programs.wallet.savejsonencfile(context ).execute(  "hsm.dat",  AV11HSMconfigSDT.ToJSonString(false, true), out  GXt_char2) ;
                  AV8error = GXt_char2;
                  if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) && AV13isMine )
                  {
                     AV14ok = AV12HsmManager.finishgeneration(AV10generation);
                  }
               }
            }
         }
         AV11HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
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
         AV11HSMconfigSDT = new GeneXus.Programs.hsm.SdtHSMconfigSDT(context);
         AV18wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV21walletTypeText = "";
         AV20rubyResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV19rubyProcessor = new GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor(context);
         AV17remaining = "";
         AV16parts = new GxSimpleCollection<string>();
         AV15part = "";
         AV12HsmManager = new GeneXus.Programs.hsm.SdtHsmManager(context);
         GXt_char2 = "";
         /* GeneXus formulas. */
      }

      private int AV10generation ;
      private int AV22GXV1 ;
      private string AV8error ;
      private string AV17remaining ;
      private string AV15part ;
      private string GXt_char2 ;
      private bool AV9found ;
      private bool AV13isMine ;
      private bool AV14ok ;
      private string AV21walletTypeText ;
      private GeneXus.Programs.hsm.SdtHSMconfigSDT AV11HSMconfigSDT ;
      private GeneXus.Programs.wallet.SdtWallet AV18wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.wallet.SdtRubyResult AV20rubyResult ;
      private GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor AV19rubyProcessor ;
      private GxSimpleCollection<string> AV16parts ;
      private GeneXus.Programs.hsm.SdtHsmManager AV12HsmManager ;
      private string aP1_error ;
   }

}
