namespace OnTopReplica {

    interface IThumbnailRegionHost {

        ThumbnailPanel ThumbnailPanel { get; }

        ThumbnailRegion SelectedThumbnailRegion { get; set; }

    }
}
