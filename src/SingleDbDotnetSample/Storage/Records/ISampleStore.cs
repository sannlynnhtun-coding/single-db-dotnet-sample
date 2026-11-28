namespace SingleDbDotnetSample.Storage.Records;

internal interface ISampleStore
{
    #region Write notes immediately and query persisted notes

    bool Add(SampleRecord note);

    SampleRecord? Find(int id);

    IReadOnlyList<SampleRecord> List();

    bool Update(SampleRecord note);

    bool Remove(int id);

    #endregion

    #region Support the original demo workflow

    IReadOnlyList<SampleRecord> SaveAndList(SampleRecord note);

    #endregion
}
